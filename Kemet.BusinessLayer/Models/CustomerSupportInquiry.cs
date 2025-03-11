using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Kemet.BusinessLayer.Models
{
    public class CustomerSupportInquiry
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; }

        [StringLength(4000)]
        public string Message { get; set; }

        public DateTime SubmissionDate { get; set; } = DateTime.Now;

        public int? StatusId { get; set; } = 1;
        public int InquiryId { get; set; }

        //[ForeignKey("UserId")]
        //public virtual User User { get; set; }

        //[ForeignKey("StatusId")]
        //public virtual Status Status { get; set; }

        //[ForeignKey("InquiryId")]
        //public virtual Inquiry Inquiry { get; set; }
    }
}
