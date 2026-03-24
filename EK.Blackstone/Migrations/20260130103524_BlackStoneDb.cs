using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EK.Blackstone.Migrations
{
    /// <inheritdoc />
    public partial class BlackStoneDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AboutPages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BannerImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BannerImageAlt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutSecTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutLeftImgUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutLeftImgAlt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutRightImgUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutRightImgAlt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutMainLeftTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutMainLeftDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutMainRightTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutMainRightDescription = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AboutPages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BookMessages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BookingDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookMessages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BookPages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LeftUpperTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LeftTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Info1Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Info1Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Info2Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Info2Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Info3Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Info3Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RightUpperTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RightTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NameTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MessageTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ButtonTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ButtonUrl = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookPages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContactMessages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Subject = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsReaded = table.Column<bool>(type: "bit", nullable: false),
                    SendDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactMessages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContactPages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BannerImgUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BannerImgAlt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MapEmbedUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Subject = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ButtonTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RightIconClass1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RightAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RightIconClass2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RightPhone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RightIconClass3 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RightEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ig1ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ig1ImageAlt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ig1IconClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ig2ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ig2ImageAlt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ig2IconClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ig3ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ig3ImageAlt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ig3IconClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ig4ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ig4ImageAlt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ig4IconClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ig5ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ig5ImageAlt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ig5IconClass = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactPages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HomePages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BannerImgUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BannerImgAlt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutLefImgUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutRighImgUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutButtonTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UAImg = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UAUpperTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UAUnderTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FoodSecTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FoodTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FoodDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FoodLefImgUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FoodRighImgUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RoomSecTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RoomTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    R1ImgUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    R1Price = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    R1Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    R2ImgUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    R2Price = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    R2Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    R3ImgUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    R3Price = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    R3Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    R4ImgUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    R4Price = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    R4Title = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HomePages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RoomPages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BannerImgUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BannerImgAlt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OffersSecTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OffersUpperTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Offers1ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Offers1ImageAlt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Offers1Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Offers1Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Offers1ButtonTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Offers1ButtonUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Offers2ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Offers2ImageAlt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Offers2Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Offers2Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Offers2ButtonTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Offers2ButtonUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Offers3ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Offers3ImageAlt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Offers3Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Offers3Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Offers3ButtonTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Offers3ButtonUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FeaturedSecTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FeaturedUpperTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FRoom1ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FRoom1ImageAlt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Room1Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Room1Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FRoom2ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FRoom2ImageAlt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Room2Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Room2Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FRoom3ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FRoom3ImageAlt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Room3Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Room3Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FRoom4ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FRoom4ImageAlt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Room4Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Room4Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QueryTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QueryButtonTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QueryButtonUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ig1ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ig1ImageAlt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ig1IconClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ig2ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ig2ImageAlt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ig2IconClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ig3ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ig3ImageAlt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ig3IconClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ig4ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ig4ImageAlt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ig4IconClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ig5ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ig5ImageAlt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ig5IconClass = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoomPages", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AboutPages");

            migrationBuilder.DropTable(
                name: "BookMessages");

            migrationBuilder.DropTable(
                name: "BookPages");

            migrationBuilder.DropTable(
                name: "ContactMessages");

            migrationBuilder.DropTable(
                name: "ContactPages");

            migrationBuilder.DropTable(
                name: "HomePages");

            migrationBuilder.DropTable(
                name: "RoomPages");
        }
    }
}
