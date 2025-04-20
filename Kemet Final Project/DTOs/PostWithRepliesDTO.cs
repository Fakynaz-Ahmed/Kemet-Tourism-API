using Kemet.BusinessLayer.DTOs;

namespace Kemet_Final_Project.DTOs
{
    public class PostWithRepliesDTO
    {
        public PostDTO DetailedPost { get; set; }
        public List<ReplyDTO> Replies { get; set; }
    }
    public class ReplyDTO
    {
        public string CommentedById { get; set; }
        public string CommentedByName { get; set; }
        public string Comment { get; set; }
        public string TimeAgo { get; set; }
    }
}
