namespace Shahm.Platform.Persistence.Migrations;

/// <summary>
/// Raw SQL used by <see cref="CatalogueMerchantsPricingR2"/> for objects EF Core cannot model.
/// </summary>
internal static class CatalogueSql
{
    /// <summary>
    /// Area match key (R4.1 <c>AREA_NAME_NORMALIZATION_R4_1.md</c>), identical in order to the web
    /// <c>normalizeAreaName</c>: trim ECMAScript whitespace, lowercase (ICU root), map أ/إ/آ→ا, ة→ه,
    /// ى→ي, then collapse whitespace runs to one space. Diacritics and tatweel are kept (E2 open).
    /// IMMUTABLE so it can back a stored generated column.
    /// </summary>
    public const string CreateNormalizeAreaName = """
        CREATE FUNCTION reference.normalize_area_name(input_name text)
        RETURNS text
        LANGUAGE sql IMMUTABLE STRICT PARALLEL SAFE
        AS $normalize$
          WITH ecma_space(chars) AS (
            VALUES (U&'\0009\000A\000B\000C\000D\0020\00A0\1680\2000\2001\2002\2003\2004\2005\2006\2007\2008\2009\200A\2028\2029\202F\205F\3000\FEFF')
          )
          SELECT pg_catalog.regexp_replace(
            pg_catalog.translate(
              pg_catalog.translate(
                pg_catalog.lower(pg_catalog.btrim(input_name, chars) COLLATE pg_catalog."und-x-icu"),
                'أإآةى', 'اااهي'
              ),
              chars, pg_catalog.repeat(' ', pg_catalog.char_length(chars))
            ) COLLATE pg_catalog."C",
            ' +', ' ', 'g'
          )
          FROM ecma_space;
        $normalize$;
        """;

    /// <summary>
    /// One child level only (D-A94): a subdivision's parent must be a top-level area, and a row that
    /// has children cannot become a subdivision. Raised as a named check violation. Concurrent area
    /// writes in one governorate are serialized by an advisory lock in the application.
    /// </summary>
    public const string CreateSingleLevelTrigger = """
        CREATE FUNCTION reference.areas_enforce_single_level()
        RETURNS trigger
        LANGUAGE plpgsql
        AS $trigger$
        BEGIN
          IF NEW.parent_area_id IS NOT NULL THEN
            IF EXISTS (SELECT 1 FROM reference.areas p WHERE p.id = NEW.parent_area_id AND p.parent_area_id IS NOT NULL) THEN
              RAISE EXCEPTION 'a subdivision cannot have subdivisions'
                USING ERRCODE = 'check_violation', CONSTRAINT = 'ck_areas_single_level', TABLE = 'areas', SCHEMA = 'reference';
            END IF;
            IF EXISTS (SELECT 1 FROM reference.areas c WHERE c.parent_area_id = NEW.id) THEN
              RAISE EXCEPTION 'an area with subdivisions cannot become a subdivision'
                USING ERRCODE = 'check_violation', CONSTRAINT = 'ck_areas_single_level', TABLE = 'areas', SCHEMA = 'reference';
            END IF;
          END IF;
          RETURN NEW;
        END;
        $trigger$;

        CREATE TRIGGER trg_areas_single_level
          BEFORE INSERT OR UPDATE OF parent_area_id ON reference.areas
          FOR EACH ROW EXECUTE FUNCTION reference.areas_enforce_single_level();
        """;

    /// <summary>
    /// Merchant categories (owner, 2026-11-27, recorded in <c>web_frontend/src/domain/types.ts</c>):
    /// the four selectable codes in this order, then the six earlier proposed codes kept only so old
    /// records stay valid (never selectable). Idempotent: an existing row is never overwritten.
    /// </summary>
    public const string SeedMerchantCategories = """
        INSERT INTO reference.merchant_categories (code, name_ar, sort_order, is_selectable) VALUES
          ('restaurant',     'مطاعم',               1, true),
          ('sweets_shop',    'محل حلويات',          2, true),
          ('online_company', 'شركات أون لاين',      3, true),
          ('online_page',    'صفحات أون لاين',      4, true),
          ('cafe',           'مقهى',                101, false),
          ('retail',         'متجر / محل تجاري',    102, false),
          ('grocery',        'بقالة / سوبر ماركت',  103, false),
          ('pharmacy',       'صيدلية',              104, false),
          ('bakery',         'مخبز',                105, false),
          ('other',          'أخرى',                106, false)
        ON CONFLICT DO NOTHING;
        """;

    /// <summary>Down: removes the functions after the areas table is gone.</summary>
    public const string DropFunctions = """
        DROP FUNCTION IF EXISTS reference.areas_enforce_single_level();
        DROP FUNCTION IF EXISTS reference.normalize_area_name(text);
        """;
}
