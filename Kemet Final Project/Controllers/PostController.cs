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
    public class PostController : ControllerBase
    {
        private readonly IUnitofWork unitOfWork;

        public PostController(IUnitofWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        [HttpPost("NewPost")]
        public async Task<ActionResult<GeneralResponse<PostDTO>>> NewPost(PostDTO postDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new GeneralResponse<PostDTO>
                {
                    Success = false,
                    Message = "Error while Creating Post",
                    Data = postDTO,
                    Errors = ModelState.Values
                        .SelectMany(e => e.Errors)
                        .Select(e => e.ErrorMessage)
                });
            }
            Post post = new Post
            {
                UserId = User.FindFirst(u => u.Type == ClaimTypes.NameIdentifier).Value,
                Title=postDTO.Title,
                Content = postDTO.Content
            };
            await unitOfWork.Posts.AddAsync(post);
            await unitOfWork.SaveAsync();
            return Ok(new GeneralResponse<PostDTO>
            {
                Success = true,
                Message = "Post Created Successfully",
                Data = postDTO,
            });
        }


        [HttpGet("{id}")]
        public async Task<ActionResult> GetPostDetails(int id)
        {
            Post? post = await unitOfWork.Posts.GetByIdAsync(id);
            if(post is null)
            {
                return BadRequest();
            }
            post.NumberSeen++;
            await unitOfWork.SaveAsync();
            return Ok();
        }

        [HttpGet]
        public async Task<ActionResult> GetAllPosts()
        {
            //var posts = await unitOfWork.Posts.FindAllAsync();

            //await unitOfWork.SaveAsync();
            return Ok(GetTimeAgo(DateTime.Now.AddDays(2).AddHours(1).AddMinutes(2)));
        }

        private string GetTimeAgo(DateTime postDate)
        {
            var timeSpan = postDate - DateTime.Now;
            Console.WriteLine(timeSpan);
            if (timeSpan.TotalMinutes < 1)
                return "Now";

            if (timeSpan.TotalMinutes < 60)
                return $"from {Math.Floor(timeSpan.TotalMinutes)} minute";

            if (timeSpan.TotalHours < 24)
                return $"from {Math.Floor(timeSpan.TotalHours)} hour";

            if (timeSpan.TotalDays < 7)
                return $"from {Math.Floor(timeSpan.TotalDays)} day";

            if (timeSpan.TotalDays < 30)
                return $"from {Math.Floor(timeSpan.TotalDays / 7)} week";

            if (timeSpan.TotalDays < 365)
                return $"from {Math.Floor(timeSpan.TotalDays / 30)} month";

            return $"from {Math.Floor(timeSpan.TotalDays / 365)} year";
        }

    }
}
