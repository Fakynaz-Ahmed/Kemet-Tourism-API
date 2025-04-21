using Kemet.BusinessLayer.DTOs;

namespace Kemet_Final_Project.DTOs
{
    public class ChatWithMessagesDTO
    {
        public ChatDTO Chat { get; set; }
        public List<MessageDTO> Messages { get; set; }
    }
}
