using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace API7authorisenew.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "icecreams",
                columns: table => new
                {
                    IceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IceName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    scoops = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_icecreams", x => x.IceId);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    role = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "icecreams",
                columns: new[] { "IceId", "IceName", "scoops" },
                values: new object[,]
                {
                    { 1, "butterscoitch", 2 },
                    { 2, "chcocloate", 3 },
                    { 3, "Mango", 1 },
                    { 4, "vanilla", 9 }
                });

            migrationBuilder.InsertData(
                table: "users",
                columns: new[] { "Id", "Email", "Name", "Password", "role" },
                values: new object[,]
                {
                    { 1, "yashwanthmalladi9@gmail.com", "yashwanth", "123321", "Admin" },
                    { 2, "magesh@gmail.com", "magesh", "123321", "User" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "icecreams");

            migrationBuilder.DropTable(
                name: "users");
        }
    }
}
