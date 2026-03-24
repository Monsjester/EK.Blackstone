using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EK.Blackstone.Models.Entities
{
    [Table("ContactPages")]
    public class ContactPage
    {
        [Key]
        [Required]
        public Guid Id { get; set; }

        public string? Title { get; set; }
        public string? BannerImgUrl { get; set; }
        public string? BannerImgAlt { get; set; }
        public string? MapEmbedUrl { get; set; }
        public string? ContactTitle { get; set; }
        public string? Message { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Subject { get; set; }
        public string? ButtonTitle { get; set; }
        //public string? ButtonUrl { get; set; } 
        public string? RightIconClass1 { get; set; }
        public string? RightAddress { get; set; }
        public string? RightIconClass2 { get; set; }
        public string? RightPhone { get; set; }
        public string? RightIconClass3 { get; set; }
        public string? RightEmail { get; set; }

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
