using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Kemet.BusinessLayer.Models;

public class Chat
{
    [Key]
    public int Id { get; set; }


    [ForeignKey("TouristId")]
    public string TouristId { get; set; }
    public ApplicationUser Tourist { get; set; }


    [ForeignKey("UserId")]
    public string UserId { get; set; }

    public ApplicationUser User { get; set; }


    public int BookingId { get; set; }
    public virtual Booking Booking { get; set; }

    
    [StringLength(1000)]
    public string MessageText { get; set; }
    public bool IsRead { get; set; } 
    public DateTime SentAt { get; set; } = DateTime.Now;


}
