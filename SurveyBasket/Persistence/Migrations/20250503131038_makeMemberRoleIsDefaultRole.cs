using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SurveyBasket.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class makeMemberRoleIsDefaultRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "211DB992-BA16-4A64-8EFB-3662AE91665",
                column: "IsDefault",
                value: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "0196679d-dd87-7824-8f0e-e4e8f67795aa",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEHML5Ru8j0siWlyQs0t7xFmWUGxHGWZ/whMsk8NaJ6FSzYIHx3D0nFSOKcyP3KxCzQ==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "211DB992-BA16-4A64-8EFB-3662AE91665",
                column: "IsDefault",
                value: false);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "0196679d-dd87-7824-8f0e-e4e8f67795aa",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEGAxwkGeKHPcPY9/SRH852AOE+svQtr5zGJQvPj/rqy50A+jyt/bMFYRm5Of/r04eQ==");
        }
    }
}
