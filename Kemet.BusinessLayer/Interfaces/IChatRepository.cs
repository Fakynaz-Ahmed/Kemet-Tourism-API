
using Kemet.BusinessLayer.DTOs;
using Kemet.BusinessLayer.Models;

namespace Kemet.BusinessLayer.Interfaces
{
    public interface IChatRepository:IRepository<Chat>
    {
        Task<Chat?> GetAllMessagesInChat(int chatId);

        IEnumerable<ChatDTO> GetAllChat(string userId);
        IEnumerable<AdminChatDTO> GetAllChat();
    }
}
