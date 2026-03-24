using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EK.Blackstone.Models.Entities
{
    [Table("BookMessages")]
    public class BookMessage
    {
        [Key]
        public Guid Id { get; set; }
        public string? FullName { get; set; }
        public string? EmailAddress { get; set; }
        public DateTime? BookingDate { get; set; }
        public DateTime? CreatedAt { get; set; }
        public bool IsActive { get; set; }
        public string? Message { get; set; }
    }

}
