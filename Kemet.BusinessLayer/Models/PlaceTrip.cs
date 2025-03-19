using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kemet.BusinessLayer.Models
{
    public class PlaceTrip
    {
        public int PlaceId { get; set; }
        public Place Place { get; set; }

        public int ServiceId { get; set; }
        public Service Service { get; set; }
        
        public string? PlaceLocation { get; set; }

        public int Order { get; set; }
        
    }
}