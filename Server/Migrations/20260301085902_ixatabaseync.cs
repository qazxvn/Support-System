using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Server.Migrations
{
    /// <inheritdoc />
    public partial class ixatabaseync : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "TicketId",
                table: "TicketAnswer",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<bool>(
                name: "IsAnswered",
                table: "Ticket",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_TicketAnswer_TicketId",
                table: "TicketAnswer",
                column: "TicketId");

            migrationBuilder.AddForeignKey(
                name: "FK_TicketAnswer_Ticket_TicketId",
                table: "TicketAnswer",
                column: "TicketId",
                principalTable: "Ticket",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TicketAnswer_Ticket_TicketId",
                table: "TicketAnswer");

            migrationBuilder.DropIndex(
                name: "IX_TicketAnswer_TicketId",
                table: "TicketAnswer");

            migrationBuilder.DropColumn(
                name: "TicketId",
                table: "TicketAnswer");

            migrationBuilder.DropColumn(
                name: "IsAnswered",
                table: "Ticket");
        }
    }
}
