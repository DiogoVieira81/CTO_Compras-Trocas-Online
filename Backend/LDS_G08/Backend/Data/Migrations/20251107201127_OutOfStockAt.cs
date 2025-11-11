using Microsoft.EntityFrameworkCore.Migrations;
using System;

#nullable disable

namespace Backend.Data.Migrations
{
    /// <inheritdoc />
    public partial class OutOfStockAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdRatings_Users_RaterId",
                table: "AdRatings");

            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Users_BuyerId",
                table: "Transactions");

            migrationBuilder.DropForeignKey(
                name: "FK_UserRatings_Users_RaterId",
                table: "UserRatings");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Quantity_Allowed_Value",
                table: "Ads");

            migrationBuilder.AddColumn<DateTime>(
                name: "OutOfStockAt",
                table: "Ads",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "AdRatings",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Quantity_Allowed_Value",
                table: "Ads",
                sql: "[Quantity] BETWEEN 0 AND 1000");

            migrationBuilder.AddForeignKey(
                name: "FK_AdRatings_Users_RaterId",
                table: "AdRatings",
                column: "RaterId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Users_BuyerId",
                table: "Transactions",
                column: "BuyerId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UserRatings_Users_RaterId",
                table: "UserRatings",
                column: "RaterId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdRatings_Users_RaterId",
                table: "AdRatings");

            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Users_BuyerId",
                table: "Transactions");

            migrationBuilder.DropForeignKey(
                name: "FK_UserRatings_Users_RaterId",
                table: "UserRatings");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Quantity_Allowed_Value",
                table: "Ads");

            migrationBuilder.DropColumn(
                name: "OutOfStockAt",
                table: "Ads");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "AdRatings",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Quantity_Allowed_Value",
                table: "Ads",
                sql: "[Quantity] BETWEEN 1 AND 1000");

            migrationBuilder.AddForeignKey(
                name: "FK_AdRatings_Users_RaterId",
                table: "AdRatings",
                column: "RaterId",
                principalTable: "Users",
                principalColumn: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Users_BuyerId",
                table: "Transactions",
                column: "BuyerId",
                principalTable: "Users",
                principalColumn: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserRatings_Users_RaterId",
                table: "UserRatings",
                column: "RaterId",
                principalTable: "Users",
                principalColumn: "UserId");
        }
    }
}