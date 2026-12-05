using System;
using Microsoft.EntityFrameworkCore.Migrations;
using NetTopologySuite.Geometries;

#nullable disable

namespace Shahm.Platform.Persistence.Migrations
{
    /// <summary>
    /// R2: Catalogue (governorates, areas/subdivisions, Merchant categories), Merchants with a PostGIS
    /// pickup point, and per-Merchant coverage and prices. Additive only; AuthIdentityR1 is unchanged.
    /// The raw SQL parts (normalization function, single-level trigger, category seed) are in
    /// <see cref="CatalogueSql"/> so the reviewed idempotent script and this migration share one text.
    /// </summary>
    public partial class CatalogueMerchantsPricingR2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "reference");

            migrationBuilder.EnsureSchema(
                name: "pricing");

            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:postgis", ",,");

            // Must exist before reference.areas, whose generated column calls it.
            migrationBuilder.Sql(CatalogueSql.CreateNormalizeAreaName);

            migrationBuilder.CreateTable(
                name: "governorates",
                schema: "reference",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name_ar = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    name_en = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_governorates", x => x.id);
                    table.CheckConstraint("ck_governorates_name_not_blank", "btrim(name_ar) <> ''");
                });

            migrationBuilder.CreateTable(
                name: "merchant_categories",
                schema: "reference",
                columns: table => new
                {
                    code = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    name_ar = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    is_selectable = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_merchant_categories", x => x.code);
                    table.CheckConstraint("ck_merchant_categories_code", "code ~ '^[a-z][a-z0-9_]*$'");
                });

            migrationBuilder.CreateTable(
                name: "areas",
                schema: "reference",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    governorate_id = table.Column<Guid>(type: "uuid", nullable: false),
                    parent_area_id = table.Column<Guid>(type: "uuid", nullable: true),
                    name_ar = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    normalized_name = table.Column<string>(type: "text", nullable: false, computedColumnSql: "reference.normalize_area_name(name_ar)", stored: true, collation: "C"),
                    name_en = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    aliases = table.Column<string[]>(type: "text[]", nullable: false, defaultValueSql: "'{}'::text[]"),
                    admin_notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_areas", x => x.id);
                    table.UniqueConstraint("uq_areas_id_governorate", x => new { x.id, x.governorate_id });
                    table.CheckConstraint("ck_areas_name_not_blank", "btrim(name_ar) <> ''");
                    table.CheckConstraint("ck_areas_not_own_parent", "parent_area_id IS NULL OR parent_area_id <> id");
                    table.ForeignKey(
                        name: "fk_areas_governorate",
                        column: x => x.governorate_id,
                        principalSchema: "reference",
                        principalTable: "governorates",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_areas_parent_within_governorate",
                        columns: x => new { x.parent_area_id, x.governorate_id },
                        principalSchema: "reference",
                        principalTable: "areas",
                        principalColumns: new[] { "id", "governorate_id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "merchants",
                schema: "accounts",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    store_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    category_code = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    store_phone_number = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_merchants", x => x.id);
                    table.CheckConstraint("ck_merchants_store_name_not_blank", "btrim(store_name) <> ''");
                    table.CheckConstraint("ck_merchants_store_phone", "store_phone_number ~ '^[0-9]{10}$'");
                    table.ForeignKey(
                        name: "fk_merchants_category",
                        column: x => x.category_code,
                        principalSchema: "reference",
                        principalTable: "merchant_categories",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_merchants_created_by",
                        column: x => x.created_by_user_id,
                        principalSchema: "auth",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_merchants_user",
                        column: x => x.user_id,
                        principalSchema: "auth",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "merchant_area_coverage",
                schema: "pricing",
                columns: table => new
                {
                    merchant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    area_id = table.Column<Guid>(type: "uuid", nullable: false),
                    enabled_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    enabled_by_user_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_merchant_area_coverage", x => new { x.merchant_id, x.area_id });
                    table.ForeignKey(
                        name: "fk_merchant_area_coverage_area",
                        column: x => x.area_id,
                        principalSchema: "reference",
                        principalTable: "areas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_merchant_area_coverage_enabled_by",
                        column: x => x.enabled_by_user_id,
                        principalSchema: "auth",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_merchant_area_coverage_merchant",
                        column: x => x.merchant_id,
                        principalSchema: "accounts",
                        principalTable: "merchants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "merchant_area_prices",
                schema: "pricing",
                columns: table => new
                {
                    merchant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    area_id = table.Column<Guid>(type: "uuid", nullable: false),
                    delivery_fee_fils = table.Column<long>(type: "bigint", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_merchant_area_prices", x => new { x.merchant_id, x.area_id });
                    table.CheckConstraint("ck_merchant_area_prices_fee_positive", "delivery_fee_fils > 0");
                    table.CheckConstraint("ck_merchant_area_prices_fee_step", "delivery_fee_fils % 500 = 0");
                    table.ForeignKey(
                        name: "fk_merchant_area_prices_area",
                        column: x => x.area_id,
                        principalSchema: "reference",
                        principalTable: "areas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_merchant_area_prices_merchant",
                        column: x => x.merchant_id,
                        principalSchema: "accounts",
                        principalTable: "merchants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_merchant_area_prices_updated_by",
                        column: x => x.updated_by_user_id,
                        principalSchema: "auth",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "merchant_pickup_locations",
                schema: "accounts",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    merchant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    area_id = table.Column<Guid>(type: "uuid", nullable: false),
                    pickup_point = table.Column<Point>(type: "geography(Point,4326)", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_merchant_pickup_locations", x => x.id);
                    table.UniqueConstraint("uq_merchant_pickups_id_merchant", x => new { x.id, x.merchant_id });
                    table.CheckConstraint("ck_merchant_pickups_coordinates", "ST_X(pickup_point::geometry) BETWEEN -180 AND 180 AND ST_Y(pickup_point::geometry) BETWEEN -90 AND 90");
                    table.CheckConstraint("ck_merchant_pickups_not_null_island", "NOT (ST_X(pickup_point::geometry) = 0 AND ST_Y(pickup_point::geometry) = 0)");
                    table.ForeignKey(
                        name: "fk_merchant_pickups_area",
                        column: x => x.area_id,
                        principalSchema: "reference",
                        principalTable: "areas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_merchant_pickups_merchant",
                        column: x => x.merchant_id,
                        principalSchema: "accounts",
                        principalTable: "merchants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_merchant_pickups_updated_by",
                        column: x => x.updated_by_user_id,
                        principalSchema: "auth",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_areas_parent_area_id",
                schema: "reference",
                table: "areas",
                column: "parent_area_id");

            migrationBuilder.CreateIndex(
                name: "ix_areas_parent_area_id_governorate_id",
                schema: "reference",
                table: "areas",
                columns: new[] { "parent_area_id", "governorate_id" });

            migrationBuilder.CreateIndex(
                name: "uq_areas_scoped_normalized_name",
                schema: "reference",
                table: "areas",
                columns: new[] { "governorate_id", "parent_area_id", "normalized_name" },
                unique: true)
                .Annotation("Npgsql:NullsDistinct", false);

            migrationBuilder.CreateIndex(
                name: "ix_merchant_area_coverage_area_id",
                schema: "pricing",
                table: "merchant_area_coverage",
                column: "area_id");

            migrationBuilder.CreateIndex(
                name: "ix_merchant_area_coverage_enabled_by_user_id",
                schema: "pricing",
                table: "merchant_area_coverage",
                column: "enabled_by_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_merchant_area_prices_area_id",
                schema: "pricing",
                table: "merchant_area_prices",
                column: "area_id");

            migrationBuilder.CreateIndex(
                name: "ix_merchant_area_prices_updated_by_user_id",
                schema: "pricing",
                table: "merchant_area_prices",
                column: "updated_by_user_id");

            migrationBuilder.CreateIndex(
                name: "uq_merchant_categories_sort_order",
                schema: "reference",
                table: "merchant_categories",
                column: "sort_order",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_merchant_pickup_locations_updated_by_user_id",
                schema: "accounts",
                table: "merchant_pickup_locations",
                column: "updated_by_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_merchant_pickups_area_id",
                schema: "accounts",
                table: "merchant_pickup_locations",
                column: "area_id");

            migrationBuilder.CreateIndex(
                name: "uq_merchant_pickups_merchant",
                schema: "accounts",
                table: "merchant_pickup_locations",
                column: "merchant_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_merchants_category_code",
                schema: "accounts",
                table: "merchants",
                column: "category_code");

            migrationBuilder.CreateIndex(
                name: "ix_merchants_created_by_user_id",
                schema: "accounts",
                table: "merchants",
                column: "created_by_user_id");

            migrationBuilder.CreateIndex(
                name: "uq_merchants_user",
                schema: "accounts",
                table: "merchants",
                column: "user_id",
                unique: true);

            migrationBuilder.Sql(CatalogueSql.CreateSingleLevelTrigger);
            migrationBuilder.Sql(CatalogueSql.SeedMerchantCategories);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "merchant_area_coverage",
                schema: "pricing");

            migrationBuilder.DropTable(
                name: "merchant_area_prices",
                schema: "pricing");

            migrationBuilder.DropTable(
                name: "merchant_pickup_locations",
                schema: "accounts");

            migrationBuilder.DropTable(
                name: "areas",
                schema: "reference");

            migrationBuilder.Sql(CatalogueSql.DropFunctions);

            migrationBuilder.DropTable(
                name: "merchants",
                schema: "accounts");

            migrationBuilder.DropTable(
                name: "governorates",
                schema: "reference");

            migrationBuilder.DropTable(
                name: "merchant_categories",
                schema: "reference");

            migrationBuilder.AlterDatabase()
                .OldAnnotation("Npgsql:PostgresExtension:postgis", ",,");
        }
    }
}
