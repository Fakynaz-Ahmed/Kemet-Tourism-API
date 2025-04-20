
using Kemet.BusinessLayer.Interfaces;
using Kemet.BusinessLayer.Models;
using Kemet_Final_Project.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Kemet_Final_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ReplyController : ControllerBase
    {
        private readonly IUnitofWork unitofWork;

        public ReplyController(IUnitofWork unitofWork)
        {
            this.unitofWork = unitofWork;
        }
        [HttpPost]
        public async Task<ActionResult> AddReply(AddReplyDTO replyDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState.Values.SelectMany(e => e.Errors).Select(e => e.ErrorMessage));
            }
            var post = unitofWork.Posts.GetById(replyDTO.PostId);
            if (post is null)
                return BadRequest();

            Reply reply = new Reply
            {
                PostId = replyDTO.PostId,
                ReplyComment = replyDTO.Content,
                UserId = User.FindFirst(u => u.Type == ClaimTypes.NameIdentifier).Value
            };
            await unitofWork.Replies.AddAsync(reply);
            await unitofWork.SaveAsync();

            return Ok(replyDTO);
        }
    }
}
