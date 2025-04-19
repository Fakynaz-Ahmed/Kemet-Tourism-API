using Kemet.BusinessLayer.DTOs;

namespace Kemet_Final_Project.DTOs
{
    public class PostWithRepliesDTO: PostDTO
    {
        public string CommentedById { get; set; } 
        public string CommentedByName { get; set; } 
        public string Comment { get; set; } 
    }
}
