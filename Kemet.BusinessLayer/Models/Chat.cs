using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Models;

public class Chat
{
    [Key]
    public int Id { get; set; }

    public int TouristId { get; set; }

    public int UserId { get; set; }

    public int BookingId { get; set; }


    [StringLength(1000)]
    public string MessageText { get; set; }
    public bool IsRead { get; set; } 
    public DateTime SentAt { get; set; } = DateTime.Now;

    //[ForeignKey("BookingId")]
    //public virtual Booking Booking { get; set; }

    //[ForeignKey("TouristId")]
    //public virtual User Tourist { get; set; }

    //[ForeignKey("UserId")]
    //public virtual User User { get; set; }
}
