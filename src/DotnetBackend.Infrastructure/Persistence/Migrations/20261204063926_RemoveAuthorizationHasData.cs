using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DotnetBackend.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RemoveAuthorizationHasData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111111"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("a6666666-6666-6666-6666-666666666666"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "CreatedAt", "Description", "Name" },
                values: new object[,]
                {
                    { new Guid("a1111111-1111-1111-1111-111111111111"), new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Utc), "View products", "Product.View" },
                    { new Guid("a2222222-2222-2222-2222-222222222222"), new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Create products", "Product.Create" },
                    { new Guid("a3333333-3333-3333-3333-333333333333"), new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Update products", "Product.Update" },
                    { new Guid("a4444444-4444-4444-4444-444444444444"), new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Delete products", "Product.Delete" },
                    { new Guid("a5555555-5555-5555-5555-555555555555"), new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Create orders", "Order.Create" },
                    { new Guid("a6666666-6666-6666-6666-666666666666"), new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Utc), "View own orders", "Order.ViewOwn" }
                });
        }
    }
}
