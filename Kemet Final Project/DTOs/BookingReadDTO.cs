namespace Kemet_Final_Project.DTOs
{
    public class BookingReadDTO
    {
        public int Id { get; set; }
        public DateTime BookingDate { get; set; }
        public string ServiceName { get; set; }
        public string TouristName { get; set; }
        public decimal PricePerPerson { get; set; }
        public int Quantity { get; set; }
        public decimal Total {  get; set; }
    }
}
