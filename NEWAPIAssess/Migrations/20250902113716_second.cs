using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NEWAPIAssess.Migrations
{
    /// <inheritdoc />
    public partial class second : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "sessionparticipant",
                columns: new[] { "SessionId", "participantId" },
                values: new object[,]
                {
                    { 1, 2 },
                    { 2, 1 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "sessionparticipant",
                keyColumns: new[] { "SessionId", "participantId" },
                keyValues: new object[] { 1, 2 });

            migrationBuilder.DeleteData(
                table: "sessionparticipant",
                keyColumns: new[] { "SessionId", "participantId" },
                keyValues: new object[] { 2, 1 });
        }
    }
}
