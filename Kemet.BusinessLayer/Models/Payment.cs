using System.ComponentModel.DataAnnotations.Schema;

namespace Kemet.BusinessLayer.Models
{
    public class Payment
    {
        public int Id { get; set; }

        
        [ForeignKey("Tourist")]
        public string TouristId { get; set; }
        public ApplicationUser Tourist { get; set; }
        
        public int BookingId { get; set; }
        public Booking Booking { get; set; }

        public decimal TotalPrice { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public DateTime PaymentDate { get; set; }

        public Status Status { get; set; }
    }
}
