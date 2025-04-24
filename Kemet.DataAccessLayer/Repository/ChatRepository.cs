
using Kemet.BusinessLayer.DTOs;
using Kemet.BusinessLayer.Interfaces;
using Kemet.BusinessLayer.Models;
using Kemet.BusinessLayer.Repository;
using Kemet.DataAccessLayer.Context;
using Microsoft.EntityFrameworkCore;
using System;

namespace Kemet.DataAccessLayer.Repository
{
    public class ChatRepository : Repository<Chat>, IChatRepository
    {
        public ChatRepository(KemetContext context) : base(context)
        {
        }

        public IEnumerable<ChatDTO> GetAllChat(string userId)
        {

            var chats = (from c in _context.Chats
                         where c.SenderId == userId || c.ReceiverId == userId
                         let lastMessage = c.Messages.OrderByDescending(m => m.SentAt).FirstOrDefault()
                         orderby lastMessage.SentAt descending
                         select new ChatDTO
                         {
                             ChatId = c.Id,
                             RecieverId = (c.SenderId == userId ? c.ReceiverId : c.SenderId),
                             RecieverName = (c.SenderId == userId ? c.Receiver.LastName : c.Sender.LastName)
                         }).ToList();
            return chats;
        }

        public IEnumerable<AdminChatDTO> GetAllChat()
        {
            var chats = (from c in _context.Chats
                         let lastMessage = c.Messages.OrderByDescending(m => m.SentAt).FirstOrDefault()
                         orderby lastMessage.SentAt descending
                         select new AdminChatDTO
                         {
                             ChatId = c.Id,
                             RecieverId = c.ReceiverId,
                             RecieverName = c.Receiver.LastName,
                             SenderId = c.SenderId,
                             SenderName = c.Sender.LastName
                         }).ToList();
            return chats;
        }

        public async Task<Chat?> GetAllMessagesInChat(int chatId)
        {
            Chat? chat = await _context.Chats
                .Where(c => c.Id == chatId)
                .Include(u => u.Receiver)
                .Include(u => u.Messages)
                    .ThenInclude(m => m.Sender)
                .FirstOrDefaultAsync();

            if (chat != null && chat.Messages != null)
            {
                chat.Messages = chat.Messages.OrderByDescending(m => m.SentAt).ToList();
            }
            return chat;
        }
    }
}
