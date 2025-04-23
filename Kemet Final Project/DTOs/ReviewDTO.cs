using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kemet_Final_Project.DTOs
{
    public class ReviewDTO
    {
        [Range(1, 5)]
        [Required(ErrorMessage ="Please Enter Rate( 1 OR 2 OR 3 OR 4 OR 5)")]
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
        public string? TouristName { get; set; }
        public string? ServiceName { get; set; }
    }
}
