using System.Net;
using Microsoft.EntityFrameworkCore;
using Shahm.IntegrationTests.Infrastructure;
using Shahm.Modules.Identity.Domain;
using Shahm.Modules.Pricing.Domain;

namespace Shahm.IntegrationTests;

/// <summary>R2 coverage, prices, price copy and Merchant destinations (D-A95).</summary>
public sealed class PricingTests(ShahmApiFactory factory) : IClassFixture<ShahmApiFactory>
{
    private sealed record World(SignedIn Admin, Guid Gov, Guid Area, Guid Sub, Guid InactiveArea, (Guid MerchantId, Guid UserId, string Username) Merchant);

    private async Task<World> SetupAsync()
    {
        var admin = await factory.AdminAsync();
        var gov = await factory.CreateGovernorateAsync(admin.AccessToken);
        var area = await factory.CreateAreaAsync(admin.AccessToken, gov, "خلدا");
        var sub = await factory.CreateAreaAsync(admin.AccessToken, gov, "الحي الشرقي", parentId: area);
        var inactive = await factory.CreateAreaAsync(admin.AccessToken, gov, "منطقة معطلة", active: false);
        var merchant = await factory.CreateMerchantAsync(admin.AccessToken, area);
        return new World(admin, gov, area, sub, inactive, merchant);
    }

    private Task<ApiResult> PriceAsync(World w, Guid areaId, long fee, bool active = true, Guid? merchantId = null) =>
        factory.CallAsync(HttpMethod.Put, $"/api/v1/admin/merchants/{merchantId ?? w.Merchant.MerchantId}/pricing/{areaId}", w.Admin.AccessToken, new { deliveryFeeFils = fee, isActive = active });

    private Task<ApiResult> CoverageAsync(World w, string action, Guid[]? ids = null, Guid? merchantId = null) =>
        factory.CallAsync(HttpMethod.Put, $"/api/v1/admin/merchants/{merchantId ?? w.Merchant.MerchantId}/coverage", w.Admin.AccessToken, new { action, areaIds = ids });

    [Fact]
    public async Task Prices_use_500_fils_steps_and_are_independent_of_coverage_and_subdivisions()
    {
        var w = await SetupAsync();
        foreach (var (fee, code) in new[] { (0L, "delivery_fee_not_positive"), (-500L, "delivery_fee_not_positive"), (1250L, "delivery_fee_step") })
            Assert.Equal(code, (await PriceAsync(w, w.Area, fee)).Body.GetProperty("errors").GetProperty("deliveryFeeFils")[0].GetString());

        var set = await PriceAsync(w, w.Area, 1500);
        Assert.Equal(HttpStatusCode.OK, set.Status);
        Assert.False(set.Body.GetProperty("covered").GetBoolean()); // A price never enables coverage.
        Assert.False(set.Body.GetProperty("orderable").GetBoolean());

        var view = await factory.CallAsync(HttpMethod.Get, $"/api/v1/admin/merchants/{w.Merchant.MerchantId}/pricing", w.Admin.AccessToken);
        var sub = view.Body.GetProperty("rows").EnumerateArray().Single(r => r.GetProperty("areaId").GetGuid() == w.Sub);
        Assert.Equal(System.Text.Json.JsonValueKind.Null, sub.GetProperty("deliveryFeeFils").ValueKind); // No inheritance from the parent.
        Assert.Equal("خلدا › الحي الشرقي", sub.GetProperty("label").GetString());

        // The database refuses a non-step fee even if the API is bypassed.
        var constraint = await factory.WithDbAsync(async db =>
        {
            try { await db.Database.ExecuteSqlAsync($"UPDATE pricing.merchant_area_prices SET delivery_fee_fils = 1250 WHERE merchant_id = {w.Merchant.MerchantId}"); return null; }
            catch (Npgsql.PostgresException e) { return e.ConstraintName; }
        });
        Assert.Equal("ck_merchant_area_prices_fee_step", constraint);
    }

    [Fact]
    public async Task Select_all_covers_only_active_destinations_adds_no_prices_and_clear_all_keeps_prices()
    {
        var w = await SetupAsync();
        await PriceAsync(w, w.Area, 2000);
        // Every active destination of the whole catalogue (other tests share this database), never the inactive one.
        var activeIds = await factory.WithDbAsync(db => db.Database.SqlQuery<Guid>($"""
            SELECT a.id AS "Value" FROM reference.areas a
            JOIN reference.governorates g ON g.id = a.governorate_id
            LEFT JOIN reference.areas p ON p.id = a.parent_area_id
            WHERE a.is_active AND g.is_active AND (p.id IS NULL OR p.is_active)
            """).ToListAsync());
        var all = await CoverageAsync(w, "enable_all_active");
        Assert.Equal(HttpStatusCode.OK, all.Status);
        Assert.Equal(activeIds.Count, all.Body.GetProperty("added").GetInt32());
        Assert.Contains(w.Area, activeIds);
        Assert.Contains(w.Sub, activeIds);
        Assert.DoesNotContain(w.InactiveArea, activeIds);
        Assert.False(await factory.WithDbAsync(db => db.Set<MerchantAreaCoverage>().AnyAsync(c => c.MerchantId == w.Merchant.MerchantId && c.AreaId == w.InactiveArea)));
        Assert.Equal(1, await factory.WithDbAsync(db => db.Set<MerchantAreaPrice>().CountAsync(p => p.MerchantId == w.Merchant.MerchantId)));

        // Unified counters are computed over the same rows the list shows.
        var view = (await factory.CallAsync(HttpMethod.Get, $"/api/v1/admin/merchants/{w.Merchant.MerchantId}/pricing", w.Admin.AccessToken)).Body;
        var counters = view.GetProperty("counters");
        var rows = view.GetProperty("rows").EnumerateArray().ToList();
        Assert.Equal(rows.Count, counters.GetProperty("destinations").GetInt32());
        Assert.Equal(activeIds.Count, counters.GetProperty("covered").GetInt32());
        Assert.Equal(1, counters.GetProperty("priced").GetInt32());
        Assert.Equal(rows.Count(r => r.GetProperty("orderable").GetBoolean()), counters.GetProperty("orderable").GetInt32());

        var clear = await CoverageAsync(w, "disable_all");
        Assert.Equal(activeIds.Count, clear.Body.GetProperty("removed").GetInt32());
        Assert.Equal(1, await factory.WithDbAsync(db => db.Set<MerchantAreaPrice>().CountAsync(p => p.MerchantId == w.Merchant.MerchantId)));

        // Explicit coverage may include an inactive area (independent states); unknown ids are refused.
        Assert.Equal(1, (await CoverageAsync(w, "enable", [w.InactiveArea])).Body.GetProperty("added").GetInt32());
        Assert.Equal("area_not_found", (await CoverageAsync(w, "enable", [Guid.NewGuid()])).Body.GetProperty("errors").GetProperty("areaIds")[0].GetString());
        Assert.Equal("action_invalid", (await CoverageAsync(w, "toggle")).Body.GetProperty("errors").GetProperty("action")[0].GetString());
    }

    [Fact]
    public async Task Destinations_need_active_merchant_pickup_area_chain_coverage_and_active_price()
    {
        var w = await SetupAsync();
        using var client = factory.Client();
        var merchant = await client.LoginAsync(w.Merchant.Username, ApiClient.StrongPassword, ClientTypes.MerchantWeb);
        async Task<System.Text.Json.JsonElement> ReadAsync() => (await factory.CallAsync(HttpMethod.Get, "/api/v1/merchant/destinations", merchant.AccessToken)).Body;

        var empty = await ReadAsync();
        Assert.False(empty.GetProperty("orderingAvailable").GetBoolean());
        Assert.Contains("no_orderable_destination", empty.GetProperty("blockers").EnumerateArray().Select(b => b.GetString()));

        await PriceAsync(w, w.Area, 1500);
        await PriceAsync(w, w.Sub, 2500);
        await CoverageAsync(w, "enable", [w.Area, w.Sub]);
        var ready = await ReadAsync();
        Assert.True(ready.GetProperty("orderingAvailable").GetBoolean());
        Assert.Equal([1500L, 2500L], ready.GetProperty("destinations").EnumerateArray().Select(d => d.GetProperty("deliveryFeeFils").GetInt64()).Order());

        // Deactivating the parent area removes both the area and its subdivision.
        await factory.CallAsync(HttpMethod.Patch, $"/api/v1/admin/areas/{w.Area}", w.Admin.AccessToken, new { nameAr = "خلدا", isActive = false });
        Assert.False((await ReadAsync()).GetProperty("orderingAvailable").GetBoolean());
        await factory.CallAsync(HttpMethod.Patch, $"/api/v1/admin/areas/{w.Area}", w.Admin.AccessToken, new { nameAr = "خلدا", isActive = true });
        // An inactive price removes just that destination.
        await PriceAsync(w, w.Sub, 2500, active: false);
        Assert.Single((await ReadAsync()).GetProperty("destinations").EnumerateArray());
        // An inactive Merchant cannot order at all.
        await factory.CallAsync(HttpMethod.Patch, $"/api/v1/admin/merchants/{w.Merchant.MerchantId}", w.Admin.AccessToken,
            new { storeName = "متجر", categoryCode = "restaurant", phoneNumber = "0791234567", isActive = false });
        var blocked = await ReadAsync();
        Assert.Contains("merchant_inactive", blocked.GetProperty("blockers").EnumerateArray().Select(b => b.GetString()));
        Assert.Empty(blocked.GetProperty("destinations").EnumerateArray());
    }

    [Fact]
    public async Task Price_copy_previews_then_writes_independent_rows_without_touching_coverage()
    {
        var w = await SetupAsync();
        var target = await factory.CreateMerchantAsync(w.Admin.AccessToken, w.Area);
        await PriceAsync(w, w.Area, 1500);
        await PriceAsync(w, w.Sub, 2000);
        await PriceAsync(w, w.Sub, 3000, merchantId: target.MerchantId);
        await CoverageAsync(w, "enable", [w.Area]); // Source coverage must not be copied.

        var same = await factory.CallAsync(HttpMethod.Post, $"/api/v1/admin/merchants/{w.Merchant.MerchantId}/pricing/copy/preview", w.Admin.AccessToken,
            new { sourceMerchantId = w.Merchant.MerchantId }, key: "");
        Assert.Equal("source_same_as_target", same.Body.GetProperty("errors").GetProperty("sourceMerchantId")[0].GetString());

        var preview = await factory.CallAsync(HttpMethod.Post, $"/api/v1/admin/merchants/{target.MerchantId}/pricing/copy/preview", w.Admin.AccessToken,
            new { sourceMerchantId = w.Merchant.MerchantId }, key: "");
        Assert.Equal(HttpStatusCode.OK, preview.Status);
        Assert.Equal((1, 1), (preview.Body.GetProperty("new").GetInt32(), preview.Body.GetProperty("updated").GetInt32()));
        Assert.Equal(1, await factory.WithDbAsync(db => db.Set<MerchantAreaPrice>().CountAsync(p => p.MerchantId == target.MerchantId))); // Preview wrote nothing.

        var version = preview.Body.GetProperty("planVersion").GetString();
        // A price change after the preview makes the confirmation stale.
        await PriceAsync(w, w.Area, 1000);
        var stale = await factory.CallAsync(HttpMethod.Post, $"/api/v1/admin/merchants/{target.MerchantId}/pricing/copy", w.Admin.AccessToken,
            new { sourceMerchantId = w.Merchant.MerchantId, planVersion = version });
        Assert.Equal("preview_outdated", stale.Code);

        var fresh = await factory.CallAsync(HttpMethod.Post, $"/api/v1/admin/merchants/{target.MerchantId}/pricing/copy/preview", w.Admin.AccessToken,
            new { sourceMerchantId = w.Merchant.MerchantId }, key: "");
        var commit = await factory.CallAsync(HttpMethod.Post, $"/api/v1/admin/merchants/{target.MerchantId}/pricing/copy", w.Admin.AccessToken,
            new { sourceMerchantId = w.Merchant.MerchantId, planVersion = fresh.Body.GetProperty("planVersion").GetString() });
        Assert.Equal(HttpStatusCode.OK, commit.Status);

        var targetPrices = await factory.WithDbAsync(db => db.Set<MerchantAreaPrice>().Where(p => p.MerchantId == target.MerchantId).ToDictionaryAsync(p => p.AreaId, p => p.DeliveryFeeFils));
        Assert.Equal(1000, targetPrices[w.Area]);
        Assert.Equal(2000, targetPrices[w.Sub]);
        Assert.Equal(0, await factory.WithDbAsync(db => db.Set<MerchantAreaCoverage>().CountAsync(c => c.MerchantId == target.MerchantId)));

        // Independent snapshot: a later source change does not follow.
        await PriceAsync(w, w.Area, 5000);
        Assert.Equal(1000, await factory.WithDbAsync(db => db.Set<MerchantAreaPrice>().Where(p => p.MerchantId == target.MerchantId && p.AreaId == w.Area).Select(p => p.DeliveryFeeFils).SingleAsync()));
        Assert.True(await factory.WithDbAsync(db => db.Set<Shahm.Platform.Audit.AuditEvent>().AnyAsync(e => e.EventType == "pricing.prices_copied" && e.ResourceId == target.MerchantId.ToString())));
    }

    [Fact]
    public async Task Concurrent_set_price_requests_with_different_keys_end_with_one_consistent_row()
    {
        var w = await SetupAsync();
        var results = await Task.WhenAll(Enumerable.Range(1, 6).Select(i => PriceAsync(w, w.Area, 500L * i)));
        Assert.All(results, r => Assert.True(r.Status is HttpStatusCode.OK or HttpStatusCode.Conflict, r.Raw));
        Assert.Equal(1, await factory.WithDbAsync(db => db.Set<MerchantAreaPrice>().CountAsync(p => p.MerchantId == w.Merchant.MerchantId && p.AreaId == w.Area)));
    }
}
