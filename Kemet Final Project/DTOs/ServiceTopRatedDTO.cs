using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Kemet_Final_Project.DTOs
{
    public class ServiceTopRatedDTO
    {
        public string Name { get; set; } = string.Empty;
        public string ServiceType { get; set; } = string.Empty;

        [MaxLength(255)]
        public string Title { get; set; }

        [MaxLength(1000)]
        public string Description { get; set; }


        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }


        [MaxLength(1000)]
        public string Images { get; set; }  // يمكنك تغييرها إلى List<string> لو تستخدم JSON


        [Column(TypeName = "decimal(5,2)")]
        public decimal? Discount { get; set; }

        public double AverageRating { get; set; }
    }
}
