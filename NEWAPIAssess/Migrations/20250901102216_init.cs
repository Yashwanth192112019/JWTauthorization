using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NEWAPIAssess.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Events",
                columns: table => new
                {
                    EventID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Events", x => x.EventID);
                });

            migrationBuilder.CreateTable(
                name: "Participannts",
                columns: table => new
                {
                    partcicpantId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Participannts", x => x.partcicpantId);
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
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Sessions",
                columns: table => new
                {
                    SessionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Speaker = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    starttime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    endtime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EventId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sessions", x => x.SessionId);
                    table.ForeignKey(
                        name: "FK_Sessions_Events_EventId",
                        column: x => x.EventId,
                        principalTable: "Events",
                        principalColumn: "EventID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "sessionparticipant",
                columns: table => new
                {
                    SessionId = table.Column<int>(type: "int", nullable: false),
                    participantId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sessionparticipant", x => new { x.SessionId, x.participantId });
                    table.ForeignKey(
                        name: "FK_sessionparticipant_Participannts_participantId",
                        column: x => x.participantId,
                        principalTable: "Participannts",
                        principalColumn: "partcicpantId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_sessionparticipant_Sessions_SessionId",
                        column: x => x.SessionId,
                        principalTable: "Sessions",
                        principalColumn: "SessionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Events",
                columns: new[] { "EventID", "Date", "Description", "Location", "Title" },
                values: new object[,]
                {
                    { 1, new DateTime(2005, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "MAny sessions here", "bangalore", "circus" },
                    { 2, new DateTime(2007, 9, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "gifts are available", "chennai", "exhibition" }
                });

            migrationBuilder.InsertData(
                table: "Participannts",
                columns: new[] { "partcicpantId", "Email", "Name", "Phone" },
                values: new object[,]
                {
                    { 1, "ppp@gmail.com", "ppp", "8985716888" },
                    { 2, "ddd@gmail.com", "ddd", "8292038292" }
                });

            migrationBuilder.InsertData(
                table: "users",
                columns: new[] { "Id", "Email", "Name", "Password", "Role" },
                values: new object[,]
                {
                    { 1, "yashwanrh@gmail.com", "yashu", "123321", "Admin" },
                    { 2, "bbb@gmail.com", "bbb", "123321", "Participant" }
                });

            migrationBuilder.InsertData(
                table: "Sessions",
                columns: new[] { "SessionId", "EventId", "Speaker", "Title", "endtime", "starttime" },
                values: new object[,]
                {
                    { 1, 1, "jawant", "throw knife", new DateTime(2025, 11, 20, 7, 7, 7, 0, DateTimeKind.Unspecified), new DateTime(2025, 11, 20, 1, 1, 1, 0, DateTimeKind.Unspecified) },
                    { 2, 2, "tharubn", "flying saucer", new DateTime(2025, 11, 20, 1, 1, 1, 0, DateTimeKind.Unspecified), new DateTime(2025, 11, 20, 1, 1, 1, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Events_EventID",
                table: "Events",
                column: "EventID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Participannts_Email",
                table: "Participannts",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Participannts_Phone",
                table: "Participannts",
                column: "Phone",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_sessionparticipant_participantId",
                table: "sessionparticipant",
                column: "participantId");

            migrationBuilder.CreateIndex(
                name: "IX_Sessions_EventId",
                table: "Sessions",
                column: "EventId");

            migrationBuilder.CreateIndex(
                name: "IX_Sessions_SessionId",
                table: "Sessions",
                column: "SessionId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "sessionparticipant");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropTable(
                name: "Participannts");

            migrationBuilder.DropTable(
                name: "Sessions");

            migrationBuilder.DropTable(
                name: "Events");
        }
    }
}
