using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Shahm.IntegrationTests.Infrastructure;
using Shahm.Modules.Catalogue.Domain;
using Shahm.Modules.Identity.Domain;
using Shahm.Platform.Audit;

namespace Shahm.IntegrationTests;

/// <summary>R2 Catalogue: categories, governorates, areas/subdivisions and area bundles (D-A94, D-A95, D-A100).</summary>
public sealed class CatalogueTests(ShahmApiFactory factory) : IClassFixture<ShahmApiFactory>
{
    [Fact]
    public async Task Categories_are_seeded_in_order_with_legacy_codes_not_selectable_and_admin_only()
    {
        var admin = await factory.AdminAsync();
        var list = await factory.CallAsync(HttpMethod.Get, "/api/v1/admin/merchant-categories", admin.AccessToken);
        Assert.Equal(HttpStatusCode.OK, list.Status);
        var rows = list.Body.EnumerateArray().Select(r => (r.GetProperty("code").GetString(), r.GetProperty("isSelectable").GetBoolean())).ToList();
        Assert.Equal([("restaurant", true), ("sweets_shop", true), ("online_company", true), ("online_page", true)], rows.Take(4));
        Assert.Equal(["cafe", "retail", "grocery", "pharmacy", "bakery", "other"], rows.Skip(4).Select(r => r.Item1));
        Assert.All(rows.Skip(4), r => Assert.False(r.Item2));

        // Category create/edit stays design-only: no write route exists.
        var create = await factory.CallAsync(HttpMethod.Post, "/api/v1/admin/merchant-categories", admin.AccessToken, new { code = "x" });
        Assert.Equal(HttpStatusCode.MethodNotAllowed, create.Status);

        var captainName = ApiClient.NewUsername("cap");
        await factory.SeedAccountAsync(ShahmRoles.Captain, captainName);
        using var client = factory.Client();
        var captain = await client.LoginAsync(captainName, ApiClient.StrongPassword, ClientTypes.CaptainMobile);
        var denied = await factory.CallAsync(HttpMethod.Get, "/api/v1/admin/merchant-categories", captain.AccessToken);
        Assert.Equal(HttpStatusCode.Forbidden, denied.Status);
    }

    [Fact]
    public async Task Governorate_create_update_are_audited_replayed_and_conflict_on_a_reused_key()
    {
        var admin = await factory.AdminAsync();
        var key = Guid.NewGuid().ToString();
        var first = await factory.CallAsync(HttpMethod.Post, "/api/v1/admin/governorates", admin.AccessToken, new { nameAr = "الزرقاء" }, key);
        Assert.Equal(HttpStatusCode.Created, first.Status);
        var id = first.Body.GetProperty("governorateId").GetGuid();
        Assert.Equal($"/api/v1/admin/governorates/{id}", first.Headers.Location!.OriginalString);

        var replay = await factory.CallAsync(HttpMethod.Post, "/api/v1/admin/governorates", admin.AccessToken, new { nameAr = "الزرقاء" }, key);
        Assert.Equal(HttpStatusCode.Created, replay.Status);
        Assert.True(replay.Headers.Contains("Idempotent-Replayed"));
        Assert.Equal(id, replay.Body.GetProperty("governorateId").GetGuid());
        var conflict = await factory.CallAsync(HttpMethod.Post, "/api/v1/admin/governorates", admin.AccessToken, new { nameAr = "مأدبا" }, key);
        Assert.Equal("idempotency_conflict", conflict.Code);

        var update = await factory.CallAsync(HttpMethod.Patch, $"/api/v1/admin/governorates/{id}", admin.AccessToken, new { nameAr = "الزرقاء", nameEn = "Zarqa", isActive = false });
        Assert.Equal(HttpStatusCode.OK, update.Status);
        Assert.False(update.Body.GetProperty("isActive").GetBoolean());
        var get = await factory.CallAsync(HttpMethod.Get, $"/api/v1/admin/governorates/{id}", admin.AccessToken);
        Assert.Equal("Zarqa", get.Body.GetProperty("nameEn").GetString());

        Assert.Equal(2, await factory.WithDbAsync(db => db.Set<AuditEvent>().CountAsync(e => e.ResourceId == id.ToString() && e.EventType.StartsWith("catalogue.governorate"))));
        var missing = await factory.CallAsync(HttpMethod.Get, $"/api/v1/admin/governorates/{Guid.NewGuid()}", admin.AccessToken);
        Assert.Equal("not_found", missing.Code);
        var badId = await factory.CallAsync(HttpMethod.Get, "/api/v1/admin/governorates/not-a-guid", admin.AccessToken);
        Assert.Equal("validation_failed", badId.Code);
    }

    [Fact]
    public async Task Area_names_are_unique_among_siblings_by_normalized_key_and_aliases_never_collide()
    {
        var admin = await factory.AdminAsync();
        var gov = await factory.CreateGovernorateAsync(admin.AccessToken);
        var other = await factory.CreateGovernorateAsync(admin.AccessToken);
        var area = await factory.CreateAreaAsync(admin.AccessToken, gov, "الجبيهة", aliases: ["جبيهة"]);

        // Same key after normalization (ة→ه, spaces) among top-level siblings → conflict.
        var dup = await factory.CallAsync(HttpMethod.Post, "/api/v1/admin/areas", admin.AccessToken, new { governorateId = gov, nameAr = "  الجبيهه " });
        Assert.Equal(HttpStatusCode.Conflict, dup.Status);
        Assert.Equal("area_name_conflict", dup.Code);
        Assert.Equal("name_exists", dup.Body.GetProperty("errors").GetProperty("nameAr")[0].GetString());

        // A name equal to a sibling's alias, and an alias equal to a sibling's name, are refused.
        var aliasName = await factory.CallAsync(HttpMethod.Post, "/api/v1/admin/areas", admin.AccessToken, new { governorateId = gov, nameAr = "جبيهه" });
        Assert.Equal("name_matches_alias", aliasName.Body.GetProperty("errors").GetProperty("nameAr")[0].GetString());
        var aliasClash = await factory.CallAsync(HttpMethod.Post, "/api/v1/admin/areas", admin.AccessToken, new { governorateId = gov, nameAr = "صويلح", aliases = new[] { "الجبيهه" } });
        Assert.Equal("alias_conflict", aliasClash.Body.GetProperty("errors").GetProperty("aliases")[0].GetString());

        // Same name is fine under a parent and in another governorate; tatweel is kept (E2 open).
        await factory.CreateAreaAsync(admin.AccessToken, gov, "الجبيهة", parentId: area);
        await factory.CreateAreaAsync(admin.AccessToken, other, "الجبيهة");
        await factory.CreateAreaAsync(admin.AccessToken, gov, "الجبيـهة");

        var child = await factory.WithDbAsync(db => db.Set<Area>().Where(a => a.ParentAreaId == area).Select(a => a.Id).SingleAsync());
        var grandchild = await factory.CallAsync(HttpMethod.Post, "/api/v1/admin/areas", admin.AccessToken, new { governorateId = gov, parentAreaId = child, nameAr = "حي" });
        Assert.Equal("parent_is_subdivision", grandchild.Body.GetProperty("errors").GetProperty("parentAreaId")[0].GetString());
        var crossGov = await factory.CallAsync(HttpMethod.Post, "/api/v1/admin/areas", admin.AccessToken, new { governorateId = other, parentAreaId = area, nameAr = "حي" });
        Assert.Equal("parent_not_found", crossGov.Body.GetProperty("errors").GetProperty("parentAreaId")[0].GetString());

        // Update keeps notes out of the audit text and refuses a rename onto a sibling.
        var update = await factory.CallAsync(HttpMethod.Patch, $"/api/v1/admin/areas/{area}", admin.AccessToken,
            new { nameAr = "الجبيهة", aliases = new[] { "جبيهة", "Jubeiha" }, adminNotes = "ملاحظة داخلية سرية", isActive = true });
        Assert.Equal(HttpStatusCode.OK, update.Status);
        Assert.Equal(1, update.Body.GetProperty("subdivisionCount").GetInt32());
        var audit = await factory.WithDbAsync(db => db.Set<AuditEvent>().Where(e => e.ResourceId == area.ToString() && e.EventType == "catalogue.area_updated").Select(e => e.Changes).SingleAsync());
        Assert.DoesNotContain("سرية", audit);
        var renameOnto = await factory.CallAsync(HttpMethod.Patch, $"/api/v1/admin/areas/{area}", admin.AccessToken, new { nameAr = "الجبيـهة", isActive = true });
        Assert.Equal("area_name_conflict", renameOnto.Code);
    }

    [Fact]
    public async Task Database_enforces_scoped_uniqueness_single_level_and_same_governorate_parent()
    {
        var admin = await factory.AdminAsync();
        var gov = await factory.CreateGovernorateAsync(admin.AccessToken);
        var other = await factory.CreateGovernorateAsync(admin.AccessToken);
        var top = await factory.CreateAreaAsync(admin.AccessToken, gov, "طبربور");
        var sub = await factory.CreateAreaAsync(admin.AccessToken, gov, "الحي الشرقي", parentId: top);

        async Task<string?> SqlErrorAsync(FormattableString sql) => await factory.WithDbAsync(async db =>
        {
            try { await db.Database.ExecuteSqlAsync(sql); return null; }
            catch (Npgsql.PostgresException e) { return e.ConstraintName; }
        });
        var now = DateTimeOffset.UtcNow;
        Assert.Equal("uq_areas_scoped_normalized_name", await SqlErrorAsync(
            $"INSERT INTO reference.areas (id, governorate_id, name_ar, is_active, created_at, updated_at) VALUES ({Guid.NewGuid()}, {gov}, ' طبربور', true, {now}, {now})"));
        Assert.Equal("ck_areas_single_level", await SqlErrorAsync(
            $"INSERT INTO reference.areas (id, governorate_id, parent_area_id, name_ar, is_active, created_at, updated_at) VALUES ({Guid.NewGuid()}, {gov}, {sub}, 'حي', true, {now}, {now})"));
        Assert.Equal("fk_areas_parent_within_governorate", await SqlErrorAsync(
            $"INSERT INTO reference.areas (id, governorate_id, parent_area_id, name_ar, is_active, created_at, updated_at) VALUES ({Guid.NewGuid()}, {other}, {top}, 'حي', true, {now}, {now})"));
        var leaf = await factory.CreateAreaAsync(admin.AccessToken, gov, "منطقة بلا تفرعات");
        Assert.Equal("ck_areas_not_own_parent", await SqlErrorAsync($"UPDATE reference.areas SET parent_area_id = id WHERE id = {leaf}"));

        // The SQL key matches the shared R4.1 fixtures.
        var keys = await factory.WithDbAsync(db => db.Database.SqlQuery<string>(
            $"SELECT reference.normalize_area_name(x) AS \"Value\" FROM unnest(ARRAY['  أم  أذينة ', 'AmMAN', 'ΟΣ', 'عَبْدون']) WITH ORDINALITY t(x, n) ORDER BY n").ToListAsync());
        Assert.Equal(["ام اذينه", "amman", "ος", "عَبْدون"], keys);
    }

    [Fact]
    public async Task Bundle_preview_writes_nothing_and_confirm_creates_all_or_nothing_reusing_existing_records()
    {
        var admin = await factory.AdminAsync();
        var gov = await factory.CreateGovernorateAsync(admin.AccessToken);
        var existing = await factory.CreateAreaAsync(admin.AccessToken, gov, "خلدا", aliases: ["خلده الغربية"]);
        await factory.CreateAreaAsync(admin.AccessToken, gov, "الحي الشرقي", parentId: existing);

        var draft = new
        {
            governorateId = gov,
            areas = new object[]
            {
                new { nameAr = "خلدا", subdivisions = new[] { new { nameAr = "الحي الشرقي" }, new { nameAr = "الحي الغربي" } } },
                new { nameAr = "تلاع العلي", aliases = new[] { "تلاع" }, adminNotes = "ملاحظة", subdivisions = new[] { new { nameAr = "شارع المدينة" } } },
            },
        };
        var before = await factory.WithDbAsync(db => db.Set<Area>().CountAsync(a => a.GovernorateId == gov));
        var preview = await factory.CallAsync(HttpMethod.Post, "/api/v1/admin/areas/bundles/preview", admin.AccessToken, draft, key: "");
        Assert.Equal(HttpStatusCode.OK, preview.Status);
        Assert.True(preview.Body.GetProperty("isValid").GetBoolean(), preview.Raw);
        var counts = preview.Body.GetProperty("counts");
        Assert.Equal((1, 2, 1, 1), (counts.GetProperty("newAreas").GetInt32(), counts.GetProperty("newSubdivisions").GetInt32(),
            counts.GetProperty("reusedAreas").GetInt32(), counts.GetProperty("reusedSubdivisions").GetInt32()));
        Assert.Equal(before, await factory.WithDbAsync(db => db.Set<Area>().CountAsync(a => a.GovernorateId == gov)));

        var version = preview.Body.GetProperty("catalogueVersion").GetString();
        var key = Guid.NewGuid().ToString();
        var commit = await factory.CallAsync(HttpMethod.Post, "/api/v1/admin/areas/bundles", admin.AccessToken, new { draft.governorateId, draft.areas, catalogueVersion = version }, key);
        Assert.Equal(HttpStatusCode.Created, commit.Status);
        Assert.Equal(3, commit.Body.GetProperty("createdAreaIds").GetArrayLength());
        Assert.Equal(before + 3, await factory.WithDbAsync(db => db.Set<Area>().CountAsync(a => a.GovernorateId == gov)));
        // The reused area is unchanged (its aliases were not replaced).
        Assert.Equal(["خلده الغربية"], await factory.WithDbAsync(db => db.Set<Area>().Where(a => a.Id == existing).Select(a => a.Aliases).SingleAsync()));

        // Double submit with the same key replays the receipt and writes nothing new.
        var again = await factory.CallAsync(HttpMethod.Post, "/api/v1/admin/areas/bundles", admin.AccessToken, new { draft.governorateId, draft.areas, catalogueVersion = version }, key);
        Assert.True(again.Headers.Contains("Idempotent-Replayed"));
        Assert.Equal(before + 3, await factory.WithDbAsync(db => db.Set<Area>().CountAsync(a => a.GovernorateId == gov)));

        // The catalogue changed since that preview: a new key with the old version is refused.
        var stale = await factory.CallAsync(HttpMethod.Post, "/api/v1/admin/areas/bundles", admin.AccessToken,
            new { governorateId = gov, areas = new[] { new { nameAr = "منطقة جديدة" } }, catalogueVersion = version });
        Assert.Equal(HttpStatusCode.Conflict, stale.Status);
        Assert.Equal("preview_outdated", stale.Code);
    }

    [Fact]
    public async Task Bundle_reports_alias_only_ambiguous_repeated_and_blank_entries_and_never_writes_them()
    {
        var admin = await factory.AdminAsync();
        var gov = await factory.CreateGovernorateAsync(admin.AccessToken);
        await factory.CreateAreaAsync(admin.AccessToken, gov, "الصويفية", aliases: ["صويفيه"]);
        await factory.CreateAreaAsync(admin.AccessToken, gov, "عبدون", aliases: ["دير غبار"]);
        await factory.CreateAreaAsync(admin.AccessToken, gov, "دير غبار الجديد", aliases: ["عبدون الجنوبي"]);

        var draft = new
        {
            governorateId = gov,
            areas = new object[]
            {
                new { nameAr = "صويفيه" },                     // alias-only match
                new { nameAr = "المدينة الرياضية" },
                new { nameAr = "المدينه الرياضيه" },            // repeated within the bundle
                new { nameAr = "   " },                         // blank
                new { nameAr = "جديدة", aliases = new[] { "عبدون" } }, // alias equal to an existing name
            },
        };
        var preview = await factory.CallAsync(HttpMethod.Post, "/api/v1/admin/areas/bundles/preview", admin.AccessToken, draft, key: "");
        Assert.False(preview.Body.GetProperty("isValid").GetBoolean());
        var errors = preview.Body.GetProperty("errors");
        Assert.Equal("alias_only_match", errors.GetProperty("areas[0].nameAr")[0].GetString());
        Assert.Equal("repeated_in_bundle", errors.GetProperty("areas[2].nameAr")[0].GetString());
        Assert.Equal("name_required", errors.GetProperty("areas[3].nameAr")[0].GetString());
        Assert.Equal("alias_conflict", errors.GetProperty("areas[4].aliases[0]")[0].GetString());

        var before = await factory.WithDbAsync(db => db.Set<Area>().CountAsync(a => a.GovernorateId == gov));
        var commit = await factory.CallAsync(HttpMethod.Post, "/api/v1/admin/areas/bundles", admin.AccessToken,
            new { draft.governorateId, draft.areas, catalogueVersion = preview.Body.GetProperty("catalogueVersion").GetString() });
        Assert.Equal(HttpStatusCode.BadRequest, commit.Status);
        Assert.Equal("validation_failed", commit.Code);
        Assert.Equal(before, await factory.WithDbAsync(db => db.Set<Area>().CountAsync(a => a.GovernorateId == gov)));
    }
}
