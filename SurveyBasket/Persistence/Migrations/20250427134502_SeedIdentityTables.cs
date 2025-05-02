using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SurveyBasket.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedIdentityTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDefault",
                table: "AspNetRoles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "AspNetRoles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "IsDefault", "IsDeleted", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "10549386-AA4F-4C97-95D6-0AE94B16B858", "746366C3-6C39-47C3-A0AF-23A21EE9BC34", false, false, "Admin", "ADMIN" },
                    { "211DB992-BA16-4A64-8EFB-3662AE91665", "DEBA2623-F963-4F2A-9E45-410A3DD66978", false, false, "Member", "MEMBER" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "0196679d-dd87-7824-8f0e-e4e8f67795aa", 0, "0196679d-dd87-7824-8f0e-e4e91b31c9b3", "admin@survey-basket.com", true, "Survey Basket", "Admin", false, null, "ADMIN@SURVEY-BASKET.COM", "ADMIN@SURVEY-BASKET.COM", "AQAAAAIAAYagAAAAEGAxwkGeKHPcPY9/SRH852AOE+svQtr5zGJQvPj/rqy50A+jyt/bMFYRm5Of/r04eQ==", null, false, "B442C9DE776A4EDABC0EDCA18F0BF9DC", false, "admin@survey-basket.com" });

            migrationBuilder.InsertData(
                table: "AspNetRoleClaims",
                columns: new[] { "Id", "ClaimType", "ClaimValue", "RoleId" },
                values: new object[,]
                {
                    { 1, "permissions", "polls:read", "10549386-AA4F-4C97-95D6-0AE94B16B858" },
                    { 2, "permissions", "polls:add", "10549386-AA4F-4C97-95D6-0AE94B16B858" },
                    { 3, "permissions", "polls:update", "10549386-AA4F-4C97-95D6-0AE94B16B858" },
                    { 4, "permissions", "polls:delete", "10549386-AA4F-4C97-95D6-0AE94B16B858" },
                    { 5, "permissions", "questions:read", "10549386-AA4F-4C97-95D6-0AE94B16B858" },
                    { 6, "permissions", "questions:add", "10549386-AA4F-4C97-95D6-0AE94B16B858" },
                    { 7, "permissions", "questions:update", "10549386-AA4F-4C97-95D6-0AE94B16B858" },
                    { 8, "permissions", "users:read", "10549386-AA4F-4C97-95D6-0AE94B16B858" },
                    { 9, "permissions", "users:add", "10549386-AA4F-4C97-95D6-0AE94B16B858" },
                    { 10, "permissions", "users:update", "10549386-AA4F-4C97-95D6-0AE94B16B858" },
                    { 11, "permissions", "roles:read", "10549386-AA4F-4C97-95D6-0AE94B16B858" },
                    { 12, "permissions", "roles:add", "10549386-AA4F-4C97-95D6-0AE94B16B858" },
                    { 13, "permissions", "roles:update", "10549386-AA4F-4C97-95D6-0AE94B16B858" },
                    { 14, "permissions", "results:read", "10549386-AA4F-4C97-95D6-0AE94B16B858" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "10549386-AA4F-4C97-95D6-0AE94B16B858", "0196679d-dd87-7824-8f0e-e4e8f67795aa" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "211DB992-BA16-4A64-8EFB-3662AE91665");

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "10549386-AA4F-4C97-95D6-0AE94B16B858", "0196679d-dd87-7824-8f0e-e4e8f67795aa" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "10549386-AA4F-4C97-95D6-0AE94B16B858");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "0196679d-dd87-7824-8f0e-e4e8f67795aa");

            migrationBuilder.DropColumn(
                name: "IsDefault",
                table: "AspNetRoles");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "AspNetRoles");
        }
    }
}
