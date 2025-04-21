using Kemet.BusinessLayer.Models;

namespace Kemet_Final_Project.DTOs
{
    public class PaymentReadDTO
    {
        public int Id { get; set; }
        public string TouristName { get; set; }
        public string ServiceName { get; set;}
        public decimal TotalPrice { get; set; }
        public string PaymentMethod { get; set; }
        public DateTime PaymentDate { get; set; }
        public string Status { get; set; }
    }
}
