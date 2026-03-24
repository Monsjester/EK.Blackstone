
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EK.Blackstone.Models.Entities
{
    [Table("ContactMessages")]
    public class ContactMessages
    {
        [Key]
        public Guid Id { get; set; }
        public string? FullName { get; set; }
        public string? EmailAddress { get; set; }
        public string? Subject { get; set; }
        public string? Message { get; set; }

        public bool IsReaded { get; set; }

        public DateTime? SendDate { get; set; }
    }
}
