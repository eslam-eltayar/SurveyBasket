using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SurveyBasket.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddDisabledColumnToAppUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDisabled",
                table: "AspNetUsers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "0196679d-dd87-7824-8f0e-e4e8f67795aa",
                columns: new[] { "IsDisabled", "PasswordHash" },
                values: new object[] { false, "AQAAAAIAAYagAAAAEF5sEISgdMRz9HQoKTXBa3qgYdkM4fFsxpMJoKaw2gcYInatVWWbwWg1zKZhs5+xRw==" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDisabled",
                table: "AspNetUsers");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "0196679d-dd87-7824-8f0e-e4e8f67795aa",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEHML5Ru8j0siWlyQs0t7xFmWUGxHGWZ/whMsk8NaJ6FSzYIHx3D0nFSOKcyP3KxCzQ==");
        }
    }
}
