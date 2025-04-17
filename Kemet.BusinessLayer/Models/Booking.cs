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

        public Service Service { get; set; }


        [ForeignKey("Tourist")]
        public string TouristId { get; set; }
        
        public ApplicationUser Tourist{ get; set; }

        public decimal PricePerPerson { get; set; }
        public int Quantity { get; set; }
        public Review ? Review { get; set; }


    }
}