

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kemet.BusinessLayer.Models
{
    public class Review
    {
        public int Id { get; set; }
        [Range(1,5)]
        public int Rating { get; set; }
        public string Comment { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [ForeignKey("Tourist")]
        public string? TouristId { get; set; }    
        public ApplicationUser Tourist { get; set; }
        
        public int BookingId { get; set; }  
        public Booking Booking { get; set; }
        
    }
}
