namespace Kemet.BusinessLayer.DTOs
{
    public class PostDTO
    {
        public string PostTitle { get; set; }
        public string AuthorId { get; set; }
        public string Author { get; set; }
        public string TimeAgo { get; set; }
        public int NumberOfComments { get; set; }
    }
}
