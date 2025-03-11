

namespace Kemet.BusinessLayer.Models
{
    public class Reply
    {
        public int Id { get; set; }
        public string ReplyComment { get; set; }
        public DateTime ReplyDate { get; set; } = DateTime.Now;
        public string? UserId { get; set; }   //Users Table
        public ApplicationUser User { get; set; }
        public int? PostId { get; set; }   //"Posts" Table
        public Post Post { get; set; } 
    }
}
