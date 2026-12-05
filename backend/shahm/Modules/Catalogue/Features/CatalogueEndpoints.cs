using Microsoft.EntityFrameworkCore;
using Shahm.Modules.Catalogue.Domain;
using Shahm.Modules.Catalogue.Infrastructure;
using Shahm.Modules.Identity.Security;
using Shahm.Platform.Audit;
using Shahm.Platform.Hosting;
using Shahm.Platform.Idempotency;
using Shahm.Platform.Persistence;
using Shahm.Platform.Problems;

namespace Shahm.Modules.Catalogue.Features;

/// <summary>Create/update body for a governorate. Update carries the full editable set.</summary>
public sealed record GovernorateUpsertRequest(string? NameAr, string? NameEn, bool? IsActive);

/// <summary>Admin view of a governorate.</summary>
public sealed record GovernorateDto(Guid GovernorateId, string NameAr, string? NameEn, bool IsActive, int AreaCount, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt);

/// <summary>
/// Create body for an area or subdivision. <see cref="ParentAreaId"/> null creates a top-level area.
/// The governorate and parent are fixed after creation (moving a destination would silently change
/// what its coverage and prices mean).
/// </summary>
public sealed record AreaCreateRequest(Guid? GovernorateId, Guid? ParentAreaId, string? NameAr, string? NameEn, string?[]? Aliases, string? AdminNotes, bool? IsActive);

/// <summary>Update body for an area: the full editable set (name, English name, aliases, notes, activity).</summary>
public sealed record AreaUpdateRequest(string? NameAr, string? NameEn, string?[]? Aliases, string? AdminNotes, bool? IsActive);

/// <summary>Admin view of an area or subdivision. Admin notes appear only in Admin DTOs.</summary>
public sealed record AdminAreaDto(
    Guid AreaId, Guid GovernorateId, Guid? ParentAreaId, string NameAr, string? NameEn, bool IsActive,
    IReadOnlyList<string> Aliases, string? AdminNotes, int SubdivisionCount, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt);

/// <summary>One Merchant category. <see cref="IsSelectable"/> false marks a legacy code kept only for old records.</summary>
public sealed record MerchantCategoryDto(string Code, string NameAr, int SortOrder, bool IsSelectable);

/// <summary>
/// Admin Catalogue routes (D-A94, D-A95): governorates, areas/subdivisions and the read-only
/// Merchant category list. Writes need <c>Idempotency-Key</c>, run in one transaction and are audited.
/// </summary>
public static class CatalogueEndpoints
{
    private static readonly ProblemKind[] ReadProblems =
        [ApiProblems.ValidationFailed, ApiProblems.AuthenticationRequired, ApiProblems.InvalidSession, ApiProblems.Forbidden, ApiProblems.NotFound, ApiProblems.ServiceUnavailable];

    private static readonly ProblemKind[] WriteProblems =
        [ApiProblems.InvalidRequest, ApiProblems.ValidationFailed, ApiProblems.InvalidIdempotencyKey, ApiProblems.AuthenticationRequired, ApiProblems.InvalidSession, ApiProblems.Forbidden, ApiProblems.NotFound, ApiProblems.IdempotencyConflict, ApiProblems.ConcurrentUpdate, ApiProblems.PayloadTooLarge, ApiProblems.UnsupportedMediaType, ApiProblems.ServiceUnavailable];

    private static readonly ProblemKind[] AreaWriteProblems = [.. WriteProblems, ApiProblems.AreaNameConflict];

    /// <summary>Maps the routes on the Admin group.</summary>
    public static void Map(RouteGroupBuilder admin)
    {
        var governorates = admin.MapGroup("/governorates").WithTags("Admin catalogue");
        governorates.MapGet("", ListGovernoratesAsync).WithName("ListGovernorates").Produces<GovernorateDto[]>().WithProblems(ReadProblems);
        governorates.MapGet("/{governorateId}", GetGovernorateAsync).WithName("GetGovernorate").Produces<GovernorateDto>().WithProblems(ReadProblems);
        governorates.MapPost("", CreateGovernorateAsync).WithName("CreateGovernorate").WithBodyLimit()
            .Produces<GovernorateDto>(StatusCodes.Status201Created).WithProblems(WriteProblems);
        governorates.MapPatch("/{governorateId}", UpdateGovernorateAsync).WithName("UpdateGovernorate").WithBodyLimit()
            .Produces<GovernorateDto>().WithProblems(WriteProblems);

        var areas = admin.MapGroup("/areas").WithTags("Admin catalogue");
        areas.MapGet("", ListAreasAsync).WithName("ListAreas").Produces<AdminAreaDto[]>().WithProblems(ReadProblems);
        areas.MapGet("/{areaId}", GetAreaAsync).WithName("GetArea").Produces<AdminAreaDto>().WithProblems(ReadProblems);
        areas.MapPost("", CreateAreaAsync).WithName("CreateArea").WithBodyLimit()
            .Produces<AdminAreaDto>(StatusCodes.Status201Created).WithProblems(AreaWriteProblems);
        areas.MapPatch("/{areaId}", UpdateAreaAsync).WithName("UpdateArea").WithBodyLimit()
            .Produces<AdminAreaDto>().WithProblems(AreaWriteProblems);

        admin.MapGet("/merchant-categories", ListCategoriesAsync).WithTags("Admin catalogue").WithName("ListMerchantCategories")
            .Produces<MerchantCategoryDto[]>().WithProblems(ReadProblems);
    }

    // ---- Governorates -------------------------------------------------------------------------

    private static async Task<IResult> ListGovernoratesAsync(ShahmDbContext db, CancellationToken ct) =>
        TypedResults.Ok(await GovernorateQuery(db, db.Set<Governorate>().AsNoTracking().OrderBy(g => g.NameAr)).ToListAsync(ct));

    private static async Task<IResult> GetGovernorateAsync(string governorateId, HttpContext http, ShahmDbContext db, CancellationToken ct)
    {
        if (RequestHelpers.ParseId(governorateId, "governorateId", http, out var id) is { } invalid) return invalid;
        var dto = await GovernorateQuery(db, db.Set<Governorate>().AsNoTracking().Where(g => g.Id == id)).SingleOrDefaultAsync(ct);
        return dto is null ? ApiProblems.Result(ApiProblems.NotFound, http) : TypedResults.Ok(dto);
    }

    private static async Task<IResult> CreateGovernorateAsync(GovernorateUpsertRequest? body, HttpContext http,
        IdempotentCommandRunner runner, ShahmDbContext db, AuditWriter audit, TimeProvider clock)
    {
        if (body is null) return ApiProblems.Result(ApiProblems.InvalidRequest, http);
        if (ValidateGovernorate(body) is { } errors) return ApiProblems.Result(ApiProblems.ValidationFailed, http, errors);
        var nameAr = body.NameAr!.Trim();
        var nameEn = RequestHelpers.Clean(body.NameEn);
        var active = body.IsActive ?? true;
        var actor = http.Current();
        return await runner.RunAsync(http, actor.UserId, "admin.governorate.create", new { nameAr, nameEn, active }, async ct =>
        {
            var now = clock.GetUtcNow();
            var row = new Governorate { Id = Guid.NewGuid(), NameAr = nameAr, NameEn = nameEn, IsActive = active, CreatedAt = now, UpdatedAt = now };
            db.Add(row);
            audit.Add(AuditTypes.GovernorateCreated, AuditTypes.Success, actor: actor.UserId, session: actor.SessionId,
                resourceType: "governorate", resourceId: row.Id.ToString("D"), changes: new { nameAr, nameEn, isActive = active });
            await db.SaveChangesAsync(ct);
            return new CommandSuccess(StatusCodes.Status201Created, ToDto(row, 0), $"/api/v1/admin/governorates/{row.Id:D}");
        });
    }

    private static async Task<IResult> UpdateGovernorateAsync(string governorateId, GovernorateUpsertRequest? body, HttpContext http,
        IdempotentCommandRunner runner, ShahmDbContext db, AuditWriter audit, TimeProvider clock)
    {
        if (RequestHelpers.ParseId(governorateId, "governorateId", http, out var id) is { } invalid) return invalid;
        if (body is null) return ApiProblems.Result(ApiProblems.InvalidRequest, http);
        if (ValidateGovernorate(body, requireActive: true) is { } errors) return ApiProblems.Result(ApiProblems.ValidationFailed, http, errors);
        var nameAr = body.NameAr!.Trim();
        var nameEn = RequestHelpers.Clean(body.NameEn);
        var active = body.IsActive!.Value;
        var actor = http.Current();
        return await runner.RunAsync(http, actor.UserId, "admin.governorate.update", new { id, nameAr, nameEn, active }, async ct =>
        {
            var row = await db.Set<Governorate>().FromSql($"SELECT * FROM reference.governorates WHERE id = {id} FOR UPDATE").SingleOrDefaultAsync(ct);
            if (row is null) return new ApiFailure(ApiProblems.NotFound);
            var changes = new Dictionary<string, object?>();
            if (row.NameAr != nameAr) changes["nameAr"] = new { from = row.NameAr, to = nameAr };
            if (row.NameEn != nameEn) changes["nameEn"] = new { from = row.NameEn, to = nameEn };
            if (row.IsActive != active) changes["isActive"] = new { from = row.IsActive, to = active };
            if (changes.Count > 0)
            {
                row.NameAr = nameAr;
                row.NameEn = nameEn;
                row.IsActive = active;
                row.UpdatedAt = clock.GetUtcNow();
                audit.Add(AuditTypes.GovernorateUpdated, AuditTypes.Success, actor: actor.UserId, session: actor.SessionId,
                    resourceType: "governorate", resourceId: id.ToString("D"), changes: changes);
                await db.SaveChangesAsync(ct);
            }
            var count = await db.Set<Area>().CountAsync(a => a.GovernorateId == id, ct);
            return new CommandSuccess(StatusCodes.Status200OK, ToDto(row, count));
        });
    }

    private static Dictionary<string, string[]>? ValidateGovernorate(GovernorateUpsertRequest body, bool requireActive = false)
    {
        var errors = new Dictionary<string, string[]>();
        if (AreaInput.ValidateName(body.NameAr) is { } nameError) errors["nameAr"] = [nameError];
        if (body.NameEn?.Trim().Length > CatalogueLimits.NameMaxLength) errors["nameEn"] = ["name_too_long"];
        if (requireActive && body.IsActive is null) errors["isActive"] = ["is_active_required"];
        return errors.Count > 0 ? errors : null;
    }

    private static IQueryable<GovernorateDto> GovernorateQuery(ShahmDbContext db, IQueryable<Governorate> source) =>
        source.Select(g => new GovernorateDto(
            g.Id, g.NameAr, g.NameEn, g.IsActive, db.Set<Area>().Count(a => a.GovernorateId == g.Id), g.CreatedAt, g.UpdatedAt));

    private static GovernorateDto ToDto(Governorate g, int areaCount) => new(g.Id, g.NameAr, g.NameEn, g.IsActive, areaCount, g.CreatedAt, g.UpdatedAt);

    // ---- Areas --------------------------------------------------------------------------------

    private static async Task<IResult> ListAreasAsync(Guid? governorateId, ShahmDbContext db, CancellationToken ct)
    {
        var query = db.Set<Area>().AsNoTracking();
        if (governorateId is { } gov) query = query.Where(a => a.GovernorateId == gov);
        return TypedResults.Ok(await AreaQuery(db, query.OrderBy(a => a.GovernorateId).ThenBy(a => a.NameAr)).ToListAsync(ct));
    }

    private static async Task<IResult> GetAreaAsync(string areaId, HttpContext http, ShahmDbContext db, CancellationToken ct)
    {
        if (RequestHelpers.ParseId(areaId, "areaId", http, out var id) is { } invalid) return invalid;
        var dto = await AreaQuery(db, db.Set<Area>().AsNoTracking().Where(a => a.Id == id)).SingleOrDefaultAsync(ct);
        return dto is null ? ApiProblems.Result(ApiProblems.NotFound, http) : TypedResults.Ok(dto);
    }

    private static async Task<IResult> CreateAreaAsync(AreaCreateRequest? body, HttpContext http,
        IdempotentCommandRunner runner, ShahmDbContext db, AreaNames names, AuditWriter audit, TimeProvider clock)
    {
        if (body is null) return ApiProblems.Result(ApiProblems.InvalidRequest, http);
        var errors = new Dictionary<string, string[]>();
        if (body.GovernorateId is null) errors["governorateId"] = ["governorate_required"];
        var (aliases, fields) = ValidateAreaFields(body.NameAr, body.NameEn, body.Aliases, body.AdminNotes, errors);
        if (errors.Count > 0) return ApiProblems.Result(ApiProblems.ValidationFailed, http, errors);

        var governorateId = body.GovernorateId!.Value;
        var parentId = body.ParentAreaId;
        var active = body.IsActive ?? true;
        var actor = http.Current();
        var fingerprint = new { governorateId, parentId, fields.NameAr, fields.NameEn, aliases, fields.AdminNotes, active };
        return await runner.RunAsync(http, actor.UserId, "admin.area.create", fingerprint, async ct =>
        {
            if (!await db.Set<Governorate>().AnyAsync(g => g.Id == governorateId, ct))
                return ApiFailure.Field(ApiProblems.ValidationFailed, "governorateId", "governorate_not_found");
            await names.LockGovernorateAsync(governorateId, ct);
            var keys = await names.KeysAsync(governorateId, ct);
            if (parentId is { } p)
            {
                var parent = keys.SingleOrDefault(k => k.Id == p);
                if (parent is null) return ApiFailure.Field(ApiProblems.ValidationFailed, "parentAreaId", "parent_not_found");
                if (parent.ParentAreaId is not null) return ApiFailure.Field(ApiProblems.ValidationFailed, "parentAreaId", "parent_is_subdivision");
            }
            if (await SiblingConflictAsync(names, keys, parentId, selfId: null, fields.NameAr, aliases, ct) is { } conflict) return conflict;

            var now = clock.GetUtcNow();
            var row = new Area
            {
                Id = Guid.NewGuid(), GovernorateId = governorateId, ParentAreaId = parentId, NameAr = fields.NameAr, NameEn = fields.NameEn,
                Aliases = aliases, AdminNotes = fields.AdminNotes, IsActive = active, CreatedAt = now, UpdatedAt = now,
            };
            db.Add(row);
            // Notes are internal text: the audit records that they were set, never their content.
            audit.Add(AuditTypes.AreaCreated, AuditTypes.Success, actor: actor.UserId, session: actor.SessionId, resourceType: "area",
                resourceId: row.Id.ToString("D"), changes: new { governorateId, parentAreaId = parentId, nameAr = fields.NameAr, aliases, isActive = active, notesSet = fields.AdminNotes is not null });
            await db.SaveChangesAsync(ct);
            return new CommandSuccess(StatusCodes.Status201Created, ToDto(row, 0), $"/api/v1/admin/areas/{row.Id:D}");
        });
    }

    private static async Task<IResult> UpdateAreaAsync(string areaId, AreaUpdateRequest? body, HttpContext http,
        IdempotentCommandRunner runner, ShahmDbContext db, AreaNames names, AuditWriter audit, TimeProvider clock)
    {
        if (RequestHelpers.ParseId(areaId, "areaId", http, out var id) is { } invalid) return invalid;
        if (body is null) return ApiProblems.Result(ApiProblems.InvalidRequest, http);
        var errors = new Dictionary<string, string[]>();
        var (aliases, fields) = ValidateAreaFields(body.NameAr, body.NameEn, body.Aliases, body.AdminNotes, errors);
        if (body.IsActive is null) errors["isActive"] = ["is_active_required"];
        if (errors.Count > 0) return ApiProblems.Result(ApiProblems.ValidationFailed, http, errors);

        var active = body.IsActive!.Value;
        var actor = http.Current();
        var fingerprint = new { id, fields.NameAr, fields.NameEn, aliases, fields.AdminNotes, active };
        return await runner.RunAsync(http, actor.UserId, "admin.area.update", fingerprint, async ct =>
        {
            var governorateId = await db.Set<Area>().Where(a => a.Id == id).Select(a => (Guid?)a.GovernorateId).SingleOrDefaultAsync(ct);
            if (governorateId is null) return new ApiFailure(ApiProblems.NotFound);
            await names.LockGovernorateAsync(governorateId.Value, ct);
            var row = await db.Set<Area>().SingleAsync(a => a.Id == id, ct);
            var keys = await names.KeysAsync(governorateId.Value, ct);
            if (await SiblingConflictAsync(names, keys, row.ParentAreaId, selfId: id, fields.NameAr, aliases, ct) is { } conflict) return conflict;

            var changes = new Dictionary<string, object?>();
            if (row.NameAr != fields.NameAr) changes["nameAr"] = new { from = row.NameAr, to = fields.NameAr };
            if (row.NameEn != fields.NameEn) changes["nameEn"] = new { from = row.NameEn, to = fields.NameEn };
            if (!row.Aliases.SequenceEqual(aliases)) changes["aliases"] = new { from = row.Aliases, to = aliases };
            if (row.AdminNotes != fields.AdminNotes) changes["notesChanged"] = true;
            if (row.IsActive != active) changes["isActive"] = new { from = row.IsActive, to = active };
            if (changes.Count > 0)
            {
                row.NameAr = fields.NameAr;
                row.NameEn = fields.NameEn;
                row.Aliases = aliases;
                row.AdminNotes = fields.AdminNotes;
                row.IsActive = active;
                row.UpdatedAt = clock.GetUtcNow();
                audit.Add(AuditTypes.AreaUpdated, AuditTypes.Success, actor: actor.UserId, session: actor.SessionId,
                    resourceType: "area", resourceId: id.ToString("D"), changes: changes);
                await db.SaveChangesAsync(ct);
                await db.Entry(row).ReloadAsync(ct); // Refreshes the generated normalized_name.
            }
            var children = await db.Set<Area>().CountAsync(a => a.ParentAreaId == id, ct);
            return new CommandSuccess(StatusCodes.Status200OK, ToDto(row, children));
        });
    }

    /// <summary>Trimmed text fields of an area write.</summary>
    private sealed record AreaFields(string NameAr, string? NameEn, string? AdminNotes);

    private static (string[] Aliases, AreaFields Fields) ValidateAreaFields(string? nameAr, string? nameEn, string?[]? rawAliases, string? notes, Dictionary<string, string[]> errors)
    {
        if (AreaInput.ValidateName(nameAr) is { } nameError) errors["nameAr"] = [nameError];
        if (nameEn?.Trim().Length > CatalogueLimits.NameMaxLength) errors["nameEn"] = ["name_too_long"];
        if (notes?.Trim().Length > CatalogueLimits.NotesMaxLength) errors["adminNotes"] = ["notes_too_long"];
        var (aliases, aliasError) = AreaInput.CleanAliases(rawAliases);
        if (aliasError is not null) errors["aliases"] = [aliasError];
        return (aliases, new AreaFields(nameAr?.Trim() ?? "", RequestHelpers.Clean(nameEn), RequestHelpers.Clean(notes)));
    }

    /// <summary>
    /// Sibling-scoped conflict check (D-A94, D-A100): the name and every alias must not match any
    /// sibling's name or alias, and the entry's own name and aliases must be distinct. Never merges.
    /// </summary>
    private static async Task<ApiFailure?> SiblingConflictAsync(AreaNames names, List<AreaKey> keys, Guid? parentId, Guid? selfId,
        string nameAr, string[] aliases, CancellationToken ct)
    {
        var inputKeys = await names.NormalizeAsync([nameAr, .. aliases], ct);
        var nameKey = inputKeys[0];
        var aliasKeys = inputKeys[1..];
        var siblings = keys.Where(k => k.ParentAreaId == parentId && k.Id != selfId).ToList();
        var errors = new Dictionary<string, string[]>();
        if (siblings.Any(s => s.NameKey == nameKey)) errors["nameAr"] = ["name_exists"];
        else if (siblings.Any(s => s.AliasKeys.Contains(nameKey))) errors["nameAr"] = ["name_matches_alias"];
        var seen = new HashSet<string>(StringComparer.Ordinal) { nameKey };
        var aliasErrors = new List<string>();
        foreach (var key in aliasKeys)
        {
            if (!seen.Add(key)) aliasErrors.Add("alias_repeated");
            else if (siblings.Any(s => s.NameKey == key || s.AliasKeys.Contains(key))) aliasErrors.Add("alias_conflict");
        }
        if (aliasErrors.Count > 0) errors["aliases"] = [.. aliasErrors.Distinct()];
        return errors.Count > 0 ? new ApiFailure(ApiProblems.AreaNameConflict, errors) : null;
    }

    private static IQueryable<AdminAreaDto> AreaQuery(ShahmDbContext db, IQueryable<Area> source) =>
        source.Select(a => new AdminAreaDto(
            a.Id, a.GovernorateId, a.ParentAreaId, a.NameAr, a.NameEn, a.IsActive, a.Aliases, a.AdminNotes,
            db.Set<Area>().Count(c => c.ParentAreaId == a.Id), a.CreatedAt, a.UpdatedAt));

    private static AdminAreaDto ToDto(Area a, int children) =>
        new(a.Id, a.GovernorateId, a.ParentAreaId, a.NameAr, a.NameEn, a.IsActive, a.Aliases, a.AdminNotes, children, a.CreatedAt, a.UpdatedAt);

    // ---- Merchant categories ------------------------------------------------------------------

    private static async Task<IResult> ListCategoriesAsync(ShahmDbContext db, CancellationToken ct) =>
        TypedResults.Ok(await db.Set<MerchantCategory>().AsNoTracking().OrderBy(c => c.SortOrder)
            .Select(c => new MerchantCategoryDto(c.Code, c.NameAr, c.SortOrder, c.IsSelectable)).ToListAsync(ct));
}
