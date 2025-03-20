using System.ComponentModel.DataAnnotations.Schema;

namespace Kemet.BusinessLayer.Models;

public class Chat
{
    public int Id { get; set; } 


    [ForeignKey("Tourist")]
    public string TouristId { get; set; }
    public ApplicationUser Tourist { get; set; }


    [ForeignKey("User")]
    public string UserId { get; set; }

    public ApplicationUser User { get; set; }
    public ICollection<Message> Messages { get; set; } = new HashSet<Message>();
}
