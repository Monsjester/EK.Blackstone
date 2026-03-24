using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EK.Blackstone.Models.Entities
{
    [Table("HomePages")]
    public class HomePage
    {
        [Key]
        [Required]
        public Guid Id { get; set; }
        #region Banner sec
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? BannerImgUrl { get; set; }
        public string? BannerImgAlt { get; set; }
        #endregion

        #region about sec
        public string? AboutTitle { get; set; }
        public string? AboutDescription { get; set; }
        public string? AboutLefImgUrl { get; set; }
        public string? AboutRighImgUrl { get; set; }
        public string? AboutButtonTitle { get; set; }

        #endregion

        #region img sec
        public string? UAImg { get; set; }
        public string? UAUpperTitle { get; set; }
        public string? UAUnderTitle { get; set; }
        #endregion

        #region food sec
        public string? FoodSecTitle { get; set; }
        public string? FoodTitle { get; set; }
        public string? FoodDescription { get; set; }
        public string? FoodLefImgUrl { get; set; }
        public string? FoodRighImgUrl { get; set; }
        #endregion

        #region Room sec
        public string? RoomSecTitle { get; set; }
        public string? RoomTitle { get; set; }
        #endregion

        #region Room1
        public string? R1ImgUrl { get; set; }
        public string? R1Price { get; set; }
        public string? R1Title { get; set; }
        #endregion
        #region Room2
        public string? R2ImgUrl { get; set; }
        public string? R2Price { get; set; }
        public string? R2Title { get; set; }
        #endregion
        #region Room3
        public string? R3ImgUrl { get; set; }
        public string? R3Price { get; set; }
        public string? R3Title { get; set; }
        #endregion
        #region Room4
        public string? R4ImgUrl { get; set; }
        public string? R4Price { get; set; }
        public string? R4Title { get; set; }
        #endregion



    }
}
