using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Kemet.BusinessLayer.Models
{
    public class Booking
    {
        [Key]
        public int Id { get; set; }

        public DateTime BookingDate { get; set; }

        public int ServiceId { get; set; }

        //public Service Service { get; set; }

        public int TouristId { get; set; }
        
        //public User User{ get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal PricePerPerson { get; set; }

        public int Quantity { get; set; }
    }
}