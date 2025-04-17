namespace Kemet_Final_Project.DTOs
{
    public class BookingCreateDTO
    {
        public DateTime BookingDate { get; set; }
        public int ServiceId { get; set; }
        public string TouristId { get; set; }
        public decimal PricePerPerson { get; set; }
        public int Quantity { get; set; }
    }
}
