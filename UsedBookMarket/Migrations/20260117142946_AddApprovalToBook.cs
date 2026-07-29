using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UsedBookMarket.Migrations
{
    /// <inheritdoc />
    public partial class AddApprovalToBook : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedAt",
                table: "Books",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "Books",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ApprovedAt",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "Books");
        }
    }
}
