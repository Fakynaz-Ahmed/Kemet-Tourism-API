using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Kemet.BusinessLayer.Models
{
    public class CustomerSupportInquiry
    {
        [Key]
        public int Id { get; set; }

        public string UserId { get; set; }
        [ForeignKey("UserId")]
        public ApplicationUser User { get; set; }

        [StringLength(4000)]
        public string Message { get; set; }

        public DateTime SubmissionDate { get; set; } = DateTime.Now;

        public Status Status { get; set; }

        public int InquiryId { get; set; }
        [ForeignKey("InquiryId")]
        public Inquiry Inquiry { get; set; }
    }
}
