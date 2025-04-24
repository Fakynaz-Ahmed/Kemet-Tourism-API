
using Kemet.BusinessLayer.DTOs;
using Kemet.BusinessLayer.Interfaces;
using Kemet.BusinessLayer.Models;
using Kemet_Final_Project.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Reflection;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Kemet_Final_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly IUnitofWork unitofWork;
        private readonly UserManager<ApplicationUser> userManager;

        public ChatController(IUnitofWork unitofWork, UserManager<ApplicationUser> userManager)
        {
            this.unitofWork = unitofWork;
            this.userManager = userManager;
        }
        [Authorize]
        [HttpPost]
        public async Task<ActionResult> Contact(NewContactDTO newContactDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState.Values
                                    .SelectMany(e => e.Errors)
                                    .Select(e => e.ErrorMessage));
            }
            var senderId = User.FindFirst(u => u.Type == ClaimTypes.NameIdentifier)?.Value;
            if (senderId == newContactDTO.RecieverId)
            {
                return BadRequest("you can't chat with your self");
            }
            Chat? chat = await unitofWork.Chats.FindAsync(c =>
            (c.SenderId == senderId && c.ReceiverId == newContactDTO.RecieverId)
            ||
            (c.SenderId == newContactDTO.RecieverId && c.ReceiverId == senderId), new string[] { "Receiver" });

            var messagesIntChatDTO = new ChatWithMessagesDTO();

            if (chat is null)
            {
                chat = new Chat
                {
                    ReceiverId = newContactDTO.RecieverId,
                    SenderId = senderId
                };
                chat.Messages = new List<Message> {
                    new Message
                    {
                        Chat=chat,
                        Content=NewContactDTO.Message,
                        SenderId=senderId,
                    }
                };
                await unitofWork.Chats.AddAsync(chat);
                await unitofWork.SaveAsync();
            }
            var getChat = await unitofWork.Chats.GetAllMessagesInChat(chat.Id);
            var messagesInChat = getChat?.Messages;
            messagesIntChatDTO.Chat.ChatId = chat.Id;
            messagesIntChatDTO.Chat.RecieverId = chat.ReceiverId;
            messagesIntChatDTO.Chat.RecieverName = chat.Receiver.LastName;
            messagesIntChatDTO.Messages = messagesInChat.Select(m => new MessageDTO
            {
                SenderId = m.SenderId,
                SenderName = m.Sender.LastName,
                Message = m.Content,
                SendAt = m.SentAt,
                IsRead = m.IsRead
            }).ToList();
            return Ok(messagesIntChatDTO);
        }


        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ChatDTO>>> GetChats()
        {
            var senderId = User.FindFirst(u => u.Type == ClaimTypes.NameIdentifier)?.Value;
            var user = await userManager.FindByIdAsync(senderId);

            var chats = unitofWork.Chats.GetAllChat(senderId);

            return Ok(chats);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("Admin")]
        public ActionResult<IEnumerable<ChatDTO>> GetAllChats()
        {
            var chats = unitofWork.Chats.GetAllChat();

            return Ok(chats);
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<IEnumerable<ChatDTO>>> GetMessagesAsync(int id)
        {
            var chat = await unitofWork.Chats.GetAllMessagesInChat(id);

            var messagesInChat = chat?.Messages;
            var messagesIntChatDTO = new ChatWithMessagesDTO
            {
                Chat = new ChatDTO
                {
                    ChatId = chat.Id,
                    RecieverId = chat.ReceiverId,
                    RecieverName = chat.Receiver.LastName
                },
            };
            messagesIntChatDTO.Messages = messagesInChat.Select(m => new MessageDTO
            {
                SenderId = m.SenderId,
                SenderName = m.Sender.LastName,
                Message = m.Content,
                SendAt = m.SentAt,
                IsRead = m.IsRead
            }).ToList();
            return Ok(messagesIntChatDTO);
        }
    }
}
