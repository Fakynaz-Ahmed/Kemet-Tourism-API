using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Kemet.BusinessLayer.Models
{
    public class Inquiry
    {
        [Key]
        public int Id { get; set; }
        public int? CategoryInquiryId { get; set; }

        [StringLength(50)]
        public string InquiryName { get; set; }

        // Self-referencing relationship
        [ForeignKey("CategoryInquiryId")]
        public Inquiry ParentInquiry { get; set; }
        public ICollection<Inquiry> SubInquiries { get; set; } = new HashSet<Inquiry>();
        public ICollection<CustomerSupportInquiry> CustomerSupportInquiries { get; set; } = new HashSet<CustomerSupportInquiry>();


    }
}
