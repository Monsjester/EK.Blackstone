using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EK.Blackstone.Models.Entities
{
    [Table("RoomPages")]
    public class RoomPage
    {
        [Key]
        public Guid Id { get; set; }
        public string? Title { get; set; }
        public string? BannerImgUrl { get; set; }
        public string? BannerImgAlt { get; set; }

        public string? OffersSecTitle { get; set; }
        public string? OffersUpperTitle { get; set; }

        #region Offers1 Section
        public string? Offers1ImageUrl { get; set; }
        public string? Offers1ImageAlt { get; set; }
        public string? Offers1Title { get; set; }
        public string? Offers1Description { get; set; }
        public string? Offers1ButtonTitle { get; set; }
        //public string? Offers1ButtonUrl { get; set; }
        #endregion
        #region Offers2 Section
        public string? Offers2ImageUrl { get; set; }
        public string? Offers2ImageAlt { get; set; }
        public string? Offers2Title { get; set; }
        public string? Offers2Description { get; set; }
        public string? Offers2ButtonTitle { get; set; }
        //public string? Offers2ButtonUrl { get; set; }
        #endregion
        #region Offers3 Section
        public string? Offers3ImageUrl { get; set; }
        public string? Offers3ImageAlt { get; set; }
        public string? Offers3Title { get; set; }
        public string? Offers3Description { get; set; }
        public string? Offers3ButtonTitle { get; set; }
        //public string? Offers3ButtonUrl { get; set; }
        #endregion

        public string? FeaturedSecTitle { get; set; }
        public string? FeaturedUpperTitle { get; set; }

        #region RoomSection

        #region Room1
        public string? FRoom1ImageUrl { get; set; }
        public string? FRoom1ImageAlt { get; set; }
        public string? Room1Title { get; set; }
        public string? Room1Description { get; set; }
        #endregion
        #region Room2
        public string? FRoom2ImageUrl { get; set; }
        public string? FRoom2ImageAlt { get; set; }
        public string? Room2Title { get; set; }
        public string? Room2Description { get; set; }
        #endregion
        #region Room3
        public string? FRoom3ImageUrl { get; set; }
        public string? FRoom3ImageAlt { get; set; }
        public string? Room3Title { get; set; }
        public string? Room3Description { get; set; }
        #endregion
        #region Room4
        public string? FRoom4ImageUrl { get; set; }
        public string? FRoom4ImageAlt { get; set; }
        public string? Room4Title { get; set; }
        public string? Room4Description { get; set; }
        #endregion

        #endregion

        public string? QueryTitle { get; set; }
        public string? QueryButtonTitle { get; set; }
        public string? QueryButtonUrl { get; set; }

        #region Ig Sec
        #region Ig1
        public string? Ig1ImageUrl { get; set; }
        public string? Ig1ImageAlt { get; set; }
        public string? Ig1IconClass { get; set; }
        #endregion
        #region Ig2
        public string? Ig2ImageUrl { get; set; }
        public string? Ig2ImageAlt { get; set; }
        public string? Ig2IconClass { get; set; }
        #endregion
        #region Ig3
        public string? Ig3ImageUrl { get; set; }
        public string? Ig3ImageAlt { get; set; }
        public string? Ig3IconClass { get; set; }
        #endregion
        #region Ig4
        public string? Ig4ImageUrl { get; set; }
        public string? Ig4ImageAlt { get; set; }
        public string? Ig4IconClass { get; set; }
        #endregion
        #region Ig5
        public string? Ig5ImageUrl { get; set; }
        public string? Ig5ImageAlt { get; set; }
        public string? Ig5IconClass { get; set; }
        #endregion

        #endregion

    }
}
