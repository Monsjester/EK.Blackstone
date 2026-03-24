using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EK.Blackstone.Models.Entities
{
    [Table("BookPages")]
    public class BookPage
    {
        [Key]
        public Guid Id { get; set; }

        #region Leftskirts
        public string? LeftUpperTitle { get; set; }
        public string? LeftTitle { get; set; }
        public string? Info1Title { get; set; }
        public string? Info1Description { get; set; }
        public string? Info2Title { get; set; }
        public string? Info2Description { get; set; }
        public string? Info3Title { get; set; }
        public string? Info3Description { get; set; }
        #endregion

        #region RightSkirts
        public string? RightUpperTitle { get; set; }
        public string? RightTitle { get; set; }
        public string? NameTitle { get; set; }
        public string? EmailTitle { get; set; }
        public string? DateTitle { get; set; }
        public string? MessageTitle { get; set; }
        public string? ButtonTitle { get; set; }
        public string? ButtonUrl { get; set; }
        #endregion

        //public virtual ICollection<BookProcessItem> ProcessItems { get; set; } = new List<BookProcessItem>();
    }
}
