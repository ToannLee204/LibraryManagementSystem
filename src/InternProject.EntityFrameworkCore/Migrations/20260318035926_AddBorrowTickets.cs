using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InternProject.Migrations
{
    /// <inheritdoc />
    public partial class AddBorrowTickets : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BorrowTicketDetails_BorrowTickets_BorrowTicketId",
                table: "BorrowTicketDetails");

            migrationBuilder.DropColumn(
                name: "CreationTime",
                table: "BorrowTicketDetails");

            migrationBuilder.DropColumn(
                name: "CreatorUserId",
                table: "BorrowTicketDetails");

            migrationBuilder.DropColumn(
                name: "DeleterUserId",
                table: "BorrowTicketDetails");

            migrationBuilder.DropColumn(
                name: "DeletionTime",
                table: "BorrowTicketDetails");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "BorrowTicketDetails");

            migrationBuilder.DropColumn(
                name: "LastModificationTime",
                table: "BorrowTicketDetails");

            migrationBuilder.DropColumn(
                name: "LastModifierUserId",
                table: "BorrowTicketDetails");

            migrationBuilder.RenameColumn(
                name: "TicketId",
                table: "BorrowTicketDetails",
                newName: "Quantity");

            migrationBuilder.RenameColumn(
                name: "Condition",
                table: "BorrowTicketDetails",
                newName: "Status");

            migrationBuilder.AlterColumn<int>(
                name: "BorrowTicketId",
                table: "BorrowTicketDetails",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_BorrowTicketDetails_BorrowTickets_BorrowTicketId",
                table: "BorrowTicketDetails",
                column: "BorrowTicketId",
                principalTable: "BorrowTickets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BorrowTicketDetails_BorrowTickets_BorrowTicketId",
                table: "BorrowTicketDetails");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "BorrowTicketDetails",
                newName: "Condition");

            migrationBuilder.RenameColumn(
                name: "Quantity",
                table: "BorrowTicketDetails",
                newName: "TicketId");

            migrationBuilder.AlterColumn<int>(
                name: "BorrowTicketId",
                table: "BorrowTicketDetails",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreationTime",
                table: "BorrowTicketDetails",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<long>(
                name: "CreatorUserId",
                table: "BorrowTicketDetails",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "DeleterUserId",
                table: "BorrowTicketDetails",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletionTime",
                table: "BorrowTicketDetails",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "BorrowTicketDetails",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModificationTime",
                table: "BorrowTicketDetails",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "LastModifierUserId",
                table: "BorrowTicketDetails",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_BorrowTicketDetails_BorrowTickets_BorrowTicketId",
                table: "BorrowTicketDetails",
                column: "BorrowTicketId",
                principalTable: "BorrowTickets",
                principalColumn: "Id");
        }
    }
}
