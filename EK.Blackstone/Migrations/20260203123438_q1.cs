using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EK.Blackstone.Migrations
{
    /// <inheritdoc />
    public partial class q1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Offers1ButtonUrl",
                table: "RoomPages");

            migrationBuilder.DropColumn(
                name: "Offers2ButtonUrl",
                table: "RoomPages");

            migrationBuilder.DropColumn(
                name: "Offers3ButtonUrl",
                table: "RoomPages");

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.AddColumn<string>(
                name: "Offers1ButtonUrl",
                table: "RoomPages",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Offers2ButtonUrl",
                table: "RoomPages",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Offers3ButtonUrl",
                table: "RoomPages",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
