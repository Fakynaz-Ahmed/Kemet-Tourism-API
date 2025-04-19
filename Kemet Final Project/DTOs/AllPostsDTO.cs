using Kemet.BusinessLayer.DTOs;

namespace Kemet_Final_Project.DTOs
{
    public class AllPostsDTO
    {
        public IEnumerable<Kemet.BusinessLayer.DTOs.PostDTO> Posts { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int TotalPosts { get; set; }
    }
}
