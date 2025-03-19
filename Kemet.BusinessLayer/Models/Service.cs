
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kemet.BusinessLayer.Models
{
    public class Service
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public string ProviderId { get; set; }
        public ApplicationUser Provider{ get; set; }

        public ServiceType ServiceType { get; set; }

        public string ApprovedById { get; set; }
        public ApplicationUser ApprovedBy { get; set; }


        [MaxLength(255)]
        public string Title { get; set; }

        
        [MaxLength(1000)]
        public string Description { get; set; }


        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        
        [MaxLength(1000)]
        public string Images { get; set; }  // يمكنك تغييرها إلى List<string> لو تستخدم JSON

        
        [MaxLength(255)]
        public string Location { get; set; }

        public Status Status { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column(TypeName = "decimal(5,2)")]
        public decimal? Discount { get; set; }

        public int? MinAge { get; set; }

        public int? Amount { get; set; }

        public ICollection<Booking> Bookings { get; set; } = new HashSet<Booking>();
        public ICollection<PlaceTrip> PlaceTrips { get; set; } = new HashSet<PlaceTrip>();

    }
}
