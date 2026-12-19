using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Planing.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class _20261219143536_ReplaceCategoriesWithTags : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Goals_Categories_CategoryId",
            table: "Goals");

        migrationBuilder.DropForeignKey(
            name: "FK_Plans_Categories_CategoryId",
            table: "Plans");

        migrationBuilder.RenameTable(name: "Categories", newName: "Tags");
        migrationBuilder.Sql("""ALTER TABLE "Tags" RENAME CONSTRAINT "PK_Categories" TO "PK_Tags";""");

        migrationBuilder.CreateTable(
            name: "GoalTags",
            columns: table => new
            {
                GoalId = table.Column<Guid>(type: "uuid", nullable: false),
                TagId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GoalTags", x => new { x.GoalId, x.TagId });
                table.ForeignKey(
                    name: "FK_GoalTags_Goals_GoalId",
                    column: x => x.GoalId,
                    principalTable: "Goals",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_GoalTags_Tags_TagId",
                    column: x => x.TagId,
                    principalTable: "Tags",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "PlanTags",
            columns: table => new
            {
                PlanId = table.Column<Guid>(type: "uuid", nullable: false),
                TagId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PlanTags", x => new { x.PlanId, x.TagId });
                table.ForeignKey(
                    name: "FK_PlanTags_Plans_PlanId",
                    column: x => x.PlanId,
                    principalTable: "Plans",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_PlanTags_Tags_TagId",
                    column: x => x.TagId,
                    principalTable: "Tags",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.Sql(
            """
            INSERT INTO "GoalTags" ("GoalId", "TagId") SELECT "Id", "CategoryId" FROM "Goals";
            INSERT INTO "PlanTags" ("PlanId", "TagId") SELECT "Id", "CategoryId" FROM "Plans";
            """);

        migrationBuilder.DropIndex(
            name: "IX_Plans_CategoryId",
            table: "Plans");

        migrationBuilder.DropIndex(
            name: "IX_Goals_CategoryId",
            table: "Goals");

        migrationBuilder.DropColumn(
            name: "CategoryId",
            table: "Plans");

        migrationBuilder.DropColumn(
            name: "CategoryId",
            table: "Goals");

        migrationBuilder.CreateIndex(
            name: "IX_GoalTags_TagId",
            table: "GoalTags",
            column: "TagId");

        migrationBuilder.CreateIndex(
            name: "IX_PlanTags_TagId",
            table: "PlanTags",
            column: "TagId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            """
            DO $$
            BEGIN
                IF EXISTS (
                    SELECT 1 FROM "Goals" g LEFT JOIN "GoalTags" t ON t."GoalId" = g."Id"
                    GROUP BY g."Id" HAVING COUNT(t."TagId") <> 1
                ) OR EXISTS (
                    SELECT 1 FROM "Plans" p LEFT JOIN "PlanTags" t ON t."PlanId" = p."Id"
                    GROUP BY p."Id" HAVING COUNT(t."TagId") <> 1
                ) THEN
                    RAISE EXCEPTION 'Rollback requires exactly one tag per goal and plan.';
                END IF;
            END $$;

            ALTER TABLE "Goals" ADD COLUMN "CategoryId" uuid;
            ALTER TABLE "Plans" ADD COLUMN "CategoryId" uuid;
            UPDATE "Goals" g SET "CategoryId" = t."TagId" FROM "GoalTags" t WHERE t."GoalId" = g."Id";
            UPDATE "Plans" p SET "CategoryId" = t."TagId" FROM "PlanTags" t WHERE t."PlanId" = p."Id";
            ALTER TABLE "Goals" ALTER COLUMN "CategoryId" SET NOT NULL;
            ALTER TABLE "Plans" ALTER COLUMN "CategoryId" SET NOT NULL;
            """);

        migrationBuilder.DropTable(name: "GoalTags");
        migrationBuilder.DropTable(name: "PlanTags");
        migrationBuilder.RenameTable(name: "Tags", newName: "Categories");
        migrationBuilder.Sql("""ALTER TABLE "Categories" RENAME CONSTRAINT "PK_Tags" TO "PK_Categories";""");

        migrationBuilder.CreateIndex(
            name: "IX_Plans_CategoryId",
            table: "Plans",
            column: "CategoryId");

        migrationBuilder.CreateIndex(
            name: "IX_Goals_CategoryId",
            table: "Goals",
            column: "CategoryId");

        migrationBuilder.AddForeignKey(
            name: "FK_Goals_Categories_CategoryId",
            table: "Goals",
            column: "CategoryId",
            principalTable: "Categories",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Plans_Categories_CategoryId",
            table: "Plans",
            column: "CategoryId",
            principalTable: "Categories",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }
}
