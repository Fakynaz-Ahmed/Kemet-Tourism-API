using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Kemet_Final_Project.DTOs
{
    public class UpdateApprovedService
    {
        public string Name { get; set; }

        public string ProviderId { get; set; }

        public  string? ApprovedById { get; set; }

        public string ServiceType { get; set; }


        [MaxLength(255)]
        public string Title { get; set; }


        [MaxLength(1000)]
        public string Description { get; set; }


        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }


        [MaxLength(1000)]
        public string Images { get; set; }
        public string Status { get; set; }
        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal? Discount { get; set; }

        public int? MinAge { get; set; }

        public int? Amount { get; set; }
        public List<string> Places { get; set; }
        //public double AverageRating { get; set; }
        //public int TotalReviews { get; set; }
    }
}
