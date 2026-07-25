using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Discount.Grpc.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPromoCodes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "promo_code",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Code = table.Column<string>(type: "TEXT", nullable: false),
                    Type = table.Column<int>(type: "INTEGER", nullable: false),
                    Value = table.Column<decimal>(type: "TEXT", nullable: false),
                    MinOrderAmount = table.Column<decimal>(type: "TEXT", nullable: false),
                    ExpiresAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    MaxUses = table.Column<int>(type: "INTEGER", nullable: false),
                    TimesUsed = table.Column<int>(type: "INTEGER", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_promo_code", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "promo_code",
                columns: new[] { "Id", "Code", "ExpiresAtUtc", "IsActive", "MaxUses", "MinOrderAmount", "TimesUsed", "Type", "Value" },
                values: new object[,]
                {
                    { 1, "SAVE10", new DateTime(2027, 12, 31, 0, 0, 0, 0, DateTimeKind.Utc), true, 1000, 10000m, 0, 0, 10m },
                    { 2, "FLAT500", new DateTime(2027, 12, 31, 0, 0, 0, 0, DateTimeKind.Utc), true, 1000, 5000m, 0, 1, 500m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_promo_code_Code",
                table: "promo_code",
                column: "Code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "promo_code");
        }
    }
}
