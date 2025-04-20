using Kemet.BusinessLayer.Models;

namespace Kemet_Final_Project.DTOs
{
    public class PaymentCreateDTO
    {
        public int BookingId { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
    }
}
