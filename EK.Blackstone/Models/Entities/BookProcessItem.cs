//using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;

//namespace EK.Blackstone.Models.Entities
//{
//    [Table("BookProcessItems")]
//    public class BookProcessItem
//    {
//        [Key]
//        public Guid Id { get; set; }
//        public byte ItemOrder { get; set; }
//        public string? IconClass { get; set; }
//        public string? Title { get; set; }
//        public string? Description { get; set; }

//        public Guid PageId { get; set; }
//        [ForeignKey(nameof(PageId))]
//        public virtual BookPage? BookPages { get; set; }
//    }
//}
