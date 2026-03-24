using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EK.Blackstone.Models.Entities
{
    [Table("AboutPages")]
    public class AboutPage
    {
        [Key]
        public Guid Id { get; set; }
        [DisplayName("Sayfa Başlığı")]
        public string? Title { get; set; }
        [ValidateNever]
        public string? BannerImageUrl { get; set; }
        public string? BannerImageAlt { get; set; }



        public string? AboutSecTitle { get; set; }
        public string? AboutTitle { get; set; }
        public string? AboutDescription { get; set; }
        [ValidateNever]
        public string? AboutLeftImgUrl { get; set; }
        public string? AboutLeftImgAlt { get; set; }
        [ValidateNever]
        public string? AboutRightImgUrl { get; set; }
        public string? AboutRightImgAlt { get; set; }


        public string? AboutMainLeftTitle { get; set; }
        public string? AboutMainLeftDescription { get; set; }

        public string? AboutMainRightTitle { get; set; }
        public string? AboutMainRightDescription { get; set; }



    }
}
