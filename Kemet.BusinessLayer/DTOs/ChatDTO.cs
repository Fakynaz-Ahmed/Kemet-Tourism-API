namespace Kemet.BusinessLayer.DTOs
{
    public class ChatDTO
    {
        public int ChatId { get; set; }

        public string RecieverId { get; set; }
        public string RecieverName { get; set; }
    }

    public class AdminChatDTO : ChatDTO
    {
        public string SenderId { get; set; }
        public string SenderName { get; set; }

    }
}
