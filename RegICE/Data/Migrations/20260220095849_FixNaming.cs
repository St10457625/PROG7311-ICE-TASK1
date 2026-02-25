using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RegICE.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixNaming : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Roles_Events_EventsId",
                table: "Roles");

            migrationBuilder.DropIndex(
                name: "IX_Roles_EventsId",
                table: "Roles");

            migrationBuilder.DropColumn(
                name: "EventsId",
                table: "Roles");

            migrationBuilder.CreateIndex(
                name: "IX_Roles_EventId",
                table: "Roles",
                column: "EventId");

            migrationBuilder.AddForeignKey(
                name: "FK_Roles_Events_EventId",
                table: "Roles",
                column: "EventId",
                principalTable: "Events",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Roles_Events_EventId",
                table: "Roles");

            migrationBuilder.DropIndex(
                name: "IX_Roles_EventId",
                table: "Roles");

            migrationBuilder.AddColumn<int>(
                name: "EventsId",
                table: "Roles",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Roles_EventsId",
                table: "Roles",
                column: "EventsId");

            migrationBuilder.AddForeignKey(
                name: "FK_Roles_Events_EventsId",
                table: "Roles",
                column: "EventsId",
                principalTable: "Events",
                principalColumn: "Id");
        }
    }
}
