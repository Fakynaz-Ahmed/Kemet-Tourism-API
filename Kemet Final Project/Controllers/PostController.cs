using Kemet.BusinessLayer.DTOs;
using Kemet.BusinessLayer.Interfaces;
using Kemet.BusinessLayer.Models;
using Kemet_Final_Project.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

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
        public async Task<ActionResult<GeneralResponse<NewPostDTO>>> NewPost(NewPostDTO postDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new GeneralResponse<NewPostDTO>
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
                Title = postDTO.Title,
                Content = postDTO.Content
            };
            await unitOfWork.Posts.AddAsync(post);
            await unitOfWork.SaveAsync();
            return Ok(new GeneralResponse<NewPostDTO>
            {
                Success = true,
                Message = "Post Created Successfully",
                Data = postDTO,
            });
        }


        [HttpGet("{id}")]
        public async Task<ActionResult> GetPostDetails(int id)
        {
            Post? post = await unitOfWork.Posts.FindAsync(p => p.Id == id, new string[] { "Replies" });
            if (post is null)
            {
                return BadRequest();
            }
            
            return Ok();
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<AllPostsDTO>> GetAllPosts(int page = 1, int filter = 1)
        {
            int totalPosts = unitOfWork.Posts.Count();
            int PageCount = 10;
            int totalPages = (int)Math.Ceiling((double)totalPosts / PageCount);

            if (totalPages == 0)
            {
                page = 1;
                totalPages = 1;
            }
            else
            {
                if (page < 1) page = 1;
                if (page > totalPages) page = totalPages;
            }

            var posts = await unitOfWork.Posts.GetPosts(PageCount * (page - 1), PageCount, filter);

            return Ok(new AllPostsDTO
            {
                Posts = posts,
                CurrentPage = page,
                TotalPages = totalPages,
                TotalPosts = totalPosts
            });
        }
    }
}
