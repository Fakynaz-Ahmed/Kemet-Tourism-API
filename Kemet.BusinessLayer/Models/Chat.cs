using System.ComponentModel.DataAnnotations.Schema;

namespace Kemet.BusinessLayer.Models;

public class Chat
{
    public int Id { get; set; } 


    [ForeignKey("Sender")]
    public string SenderId { get; set; }
    public ApplicationUser Sender { get; set; }


    [ForeignKey("Receiver")]
    public string ReceiverId { get; set; }

    public ApplicationUser Receiver { get; set; }
    public ICollection<Message> Messages { get; set; } = new HashSet<Message>();
}
