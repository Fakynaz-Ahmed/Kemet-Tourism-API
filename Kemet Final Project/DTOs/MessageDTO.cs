namespace Kemet_Final_Project.DTOs
{
    public class MessageDTO
    {
        public string SenderId { get; set; }
        public string SenderName { get; set; }

        public string Message { get; set; }
        public DateTime SendAt { get; set; }
        public bool IsRead { get; set; }
    }
}
