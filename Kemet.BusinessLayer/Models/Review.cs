

namespace Kemet.BusinessLayer.Models
{
    public class Review
    {
        public int Id { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string? UserId { get; set; }    // depends on "Users" table
        public ApplicationUser User { get; set; }
        public int? BookingId { get; set; }  //depends on "Booking" table
        public Booking Booking { get; set; }
        
    }
}
