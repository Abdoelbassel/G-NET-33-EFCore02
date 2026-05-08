using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConsoleApp32.Migrations
{
    /// <inheritdoc />
    public partial class AddSelfRelationShipSessions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ParentEventId",
                table: "Event",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Event_ParentEventId",
                table: "Event",
                column: "ParentEventId");

            migrationBuilder.AddForeignKey(
                name: "FK_Event_Event_ParentEventId",
                table: "Event",
                column: "ParentEventId",
                principalTable: "Event",
                principalColumn: "EventId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Event_Event_ParentEventId",
                table: "Event");

            migrationBuilder.DropIndex(
                name: "IX_Event_ParentEventId",
                table: "Event");

            migrationBuilder.DropColumn(
                name: "ParentEventId",
                table: "Event");
        }
    }
}
