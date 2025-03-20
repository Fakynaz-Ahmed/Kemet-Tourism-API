using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Kemet.BusinessLayer.Models
{
    public class Ticket
    {
        public int Id { get; set; }

        [ForeignKey("User")]
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public int InquiryId { get; set; }
        public Inquiry Inquiry { get; set; }


        [StringLength(4000)]
        public string Content { get; set; }

        public DateTime SubmissionDate { get; set; } = DateTime.Now;

        public Status Status { get; set; }

    }
}
