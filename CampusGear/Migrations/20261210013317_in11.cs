using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CampusGear.Migrations
{
    /// <inheritdoc />
    public partial class in11 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName" },
                values: new object[] { 101, "Electronics" });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "Email", "FirstName", "LastName", "StudentNumber" },
                values: new object[,]
                {
                    { 201, "smith@example.com", "James", "Smith", "991155556" },
                    { 202, "eve@example.com", "Eve", "Smith", "991177772" }
                });

            migrationBuilder.InsertData(
                table: "Equipments",
                columns: new[] { "EquipmentId", "CategoryId", "Condition", "Description", "EquipmentName", "IsAvailable", "Location" },
                values: new object[,]
                {
                    { 101, 101, "Good", "Dell Laptop", "Laptop", true, "Room 101" },
                    { 102, 101, "Good", "Canon Camera", "Camera", true, "Room 102" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Equipments",
                keyColumn: "EquipmentId",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Equipments",
                keyColumn: "EquipmentId",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 201);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 202);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 101);
        }
    }
}
