using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Discount.Grpc.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCouponSeedAmounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "coupon",
                keyColumn: "Id",
                keyValue: 1,
                column: "Amount",
                value: 5000);

            migrationBuilder.UpdateData(
                table: "coupon",
                keyColumn: "Id",
                keyValue: 2,
                column: "Amount",
                value: 3000);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "coupon",
                keyColumn: "Id",
                keyValue: 1,
                column: "Amount",
                value: 150);

            migrationBuilder.UpdateData(
                table: "coupon",
                keyColumn: "Id",
                keyValue: 2,
                column: "Amount",
                value: 100);
        }
    }
}
