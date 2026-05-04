using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LoopedAPI.Migrations
{
    /// <inheritdoc />
    public partial class SoftDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "DeletedOnUtc",
                table: "UserGroupListings",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "UserGroupListings",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "DeletedOnUtc",
                table: "GroupListings",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "GroupListings",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeletedOnUtc",
                table: "UserGroupListings");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "UserGroupListings");

            migrationBuilder.DropColumn(
                name: "DeletedOnUtc",
                table: "GroupListings");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "GroupListings");
        }
    }
}
