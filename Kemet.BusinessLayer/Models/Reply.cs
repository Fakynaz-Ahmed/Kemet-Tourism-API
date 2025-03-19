

using System.ComponentModel.DataAnnotations.Schema;

namespace Kemet.BusinessLayer.Models
{
    public class Reply
    {
        public int Id { get; set; }
        public string ReplyComment { get; set; }
        public DateTime ReplyDate { get; set; } = DateTime.Now;

        [ForeignKey("User")]
        public string? UserId { get; set; }   
        public ApplicationUser User { get; set; }
        public int? PostId { get; set; }   
        public Post Post { get; set; } 
    }
}
