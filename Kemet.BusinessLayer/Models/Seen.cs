

namespace Kemet.BusinessLayer.Models
{
    public class Seen
    {
        public int Id { get; set; }
        public string UserId { get; set; }  //It depends on "Users" table
        public ApplicationUser User { get; set; }
        public int PostId { get; set; }  //It depends on "CommunityPosts" table
        public Post Post { get; set; }
       
    }
}
