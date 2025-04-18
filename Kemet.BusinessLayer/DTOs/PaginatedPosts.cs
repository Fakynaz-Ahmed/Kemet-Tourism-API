namespace Kemet.BusinessLayer.DTOs
{
    public class PaginatedPosts
    {
        public string PostTitle { get; set; }
        public string Author { get; set; }
        public DateTime CreatedAt { get; set; }

        public int NumberOfSeen { get; set; }
        public int NumberOfComments{ get; set; }
        public int NumberOfLikes{ get; set; }
    }
}
