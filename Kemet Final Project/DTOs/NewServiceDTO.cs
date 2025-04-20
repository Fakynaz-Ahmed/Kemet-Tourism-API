using Kemet.BusinessLayer.Models;

namespace Kemet_Final_Project.DTOs
{
    public class NewServiceDTO
    {
        public string ProviderId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal? Discount { get; set; }
        public int? MinAge { get; set; }
        public int? Amount { get; set; }
        public string Images { get; set; }  
        public ServiceType ServiceType { get; set; }
        public ICollection<PlaceTrip> PlaceTrips { get; set; } = new HashSet<PlaceTrip>();

    }
}
