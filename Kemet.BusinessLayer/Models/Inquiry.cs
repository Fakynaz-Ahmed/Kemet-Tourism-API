using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Kemet.BusinessLayer.Models
{
    public class Inquiry
    {
        [Key]
        public int Id { get; set; }

        public int? CategoryInquiryId { get; set; }
        // Self-referencing relationship
        [ForeignKey("CategoryInquiryId")]
        public Inquiry CategoryInquiry { get; set; }


        [StringLength(50)]
        public string Name { get; set; }
        
        public ICollection<Inquiry> SubInquiries { get; set; } = new HashSet<Inquiry>();
        public ICollection<Ticket> CustomerSupportInquiries { get; set; } = new HashSet<Ticket>();

    }
}
