

using System.ComponentModel.DataAnnotations.Schema;

namespace Kemet.BusinessLayer.Models
{
    public class Reaction
    {
        public int Id { get; set; }
        public ReactionType Type { get; set; }  //enum to store react values 

        [ForeignKey("User")]
        public string? UserId { get; set; }
        public ApplicationUser User { get; set; }
        public int? PostId { get; set; }
        public Post Post { get; set; }
        public int? ReplyId { get; set; }
        public Reply Reply { get; set; }
    }
}
