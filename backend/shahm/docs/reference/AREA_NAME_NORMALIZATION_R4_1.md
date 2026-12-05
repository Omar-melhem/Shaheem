# `reference.normalize_area_name` · R4.1 design specification

The same key supports `areas.normalized_name` and sibling-level uniqueness. Preserve the existing `normalizeAreaName` order from `web_frontend/src/domain/regions.ts`: trim JavaScript whitespace, lowercase, unify the five Arabic letters, then collapse each remaining whitespace run to one space. Preserve diacritics, tatweel and distinctions outside those mappings. E2 stays open.

This is the candidate SQL definition to review in the target database before the first migration. It uses UTF-8 and a PostgreSQL build with deterministic ICU root collation available as `pg_catalog."und-x-icu"`. The generated key itself uses `pg_catalog."C"` for exact equality of the normalized keys. `IMMUTABLE` permits the stored generation expression. Verify the Unicode and ICU versions against the target web/runtime fixtures; changing case rules or ICU can require recomputing stored keys, resolving collisions and rebuilding the unique constraint in a controlled migration. [Generated columns](https://www.postgresql.org/docs/current/ddl-generated-columns.html) · [PostgreSQL collation](https://www.postgresql.org/docs/current/collation.html) · [ECMAScript lowercasing](https://tc39.es/ecma262/multipage/text-processing.html#sec-string.prototype.tolowercase)

```sql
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
```

The column and scoped constraint are defined on `reference.areas` as follows. Review normalized collisions before applying this to any existing data.

```sql
normalized_name text COLLATE pg_catalog."C"
  GENERATED ALWAYS AS (reference.normalize_area_name(name_ar)) STORED NOT NULL,
CONSTRAINT uq_areas_scoped_normalized_name
  UNIQUE NULLS NOT DISTINCT (governorate_id, parent_area_id, normalized_name)
```

Examples to retain in a shared test set:

| Input | Key | Why |
|---|---|---|
| `  أم  أذينة ` | `ام اذينه` | Arabic mapping and whitespace collapse |
| `AmMAN` | `amman` | Case conversion |
| `الجبيهة` and `الجبيهه` | `الجبيهه` | Same sibling match key |
| `خلدا` and `خلـدا` | `خلدا` and `خلـدا` | Tatweel retained pending E2 |
| `عَبْدون` and `عبدون` | `عَبْدون` and `عبدون` | Diacritics retained pending E2 |
| `İSTANBUL` | `i̇stanbul` | Unicode lowercase expansion, no accent stripping |
| `ΟΣ` | `ος` | Context-sensitive final sigma |

Keep the same fixture set for UI, API and SQL. Coverage should include the actual area data, every ECMAScript whitespace character and Unicode lowercasing edge cases. A limited fixture pass does not prove parity for every Unicode version or hosting environment.
