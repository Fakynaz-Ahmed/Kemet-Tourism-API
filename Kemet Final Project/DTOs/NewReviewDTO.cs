using System.ComponentModel.DataAnnotations;

namespace Kemet_Final_Project.DTOs
{
    public class NewReviewDTO
    {
        [Range(1, 5)]
        [Required(ErrorMessage = "Please Enter Rate( 1 OR 2 OR 3 OR 4 OR 5)")]
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
    }
}
