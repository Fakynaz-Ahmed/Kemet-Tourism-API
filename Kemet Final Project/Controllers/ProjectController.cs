using System.Diagnostics.Contracts;
using System.Security.Claims;
using Kemet.BusinessLayer.Interfaces;
using Kemet.BusinessLayer.Models;
using Kemet_Final_Project.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Kemet_Final_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectController : ControllerBase
    {
        private readonly IUnitofWork _unitOfWork;
        public ProjectController(IUnitofWork unitofWork)
        {
            _unitOfWork = unitofWork;

        }
        [Authorize(Roles = "Admin,Tourist,Provider")]
        [HttpGet("AllProjects")]
        public async Task<IActionResult> GetAllProjects([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? userId = null, [FromQuery] DateTime? date = null)
        {
            var role = User.FindFirstValue(ClaimTypes.Role);
            var CurrentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var projects = await _unitOfWork.Projects.GetAllWithUserAsync();

            if (role == "Provider")
            {
                projects = projects.Where(p => p.UserId == CurrentUserId);
            }
            if (role == "Admin" && !string.IsNullOrWhiteSpace(userId))
            {
                projects = projects.Where(p => p.UserId == userId);
            }
            if (date.HasValue)
            {
                projects = projects.Where(p => p.UploadDate.Date == date.Value.Date);
            }
            var totalCount = projects.Count();
            var result = projects.Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new ProjectReadDTO
                {
                    Id = p.Id,
                    Images = p.Images,
                    Description = p.Description,
                    UploadDate = p.UploadDate,
                    ProviderName = $"{p.User.FirstName} {p.User.LastName}"
                }).ToList();

            return Ok(new
            {
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                Data = result
            });
        }
        [Authorize(Roles = "Admin,Provider")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProjectBuId(int id)
        {
            var role = User.FindFirstValue(ClaimTypes.Role);
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var project = await _unitOfWork.Projects.GetByIdWithUserAsync(id);
            if (project == null)
                return NotFound("Project not found.");
            if (role == "Provider" && project.UserId != currentUserId)
                return Forbid("Not Authorized");
            var result = new ProjectReadDTO
            {
                Id = project.Id,
                Images = project.Images,
                Description = project.Description,
                UploadDate = project.UploadDate,
                ProviderName = $"{project.User.FirstName} {project.User.LastName}"
            };
            return Ok(result);
        }

        [Authorize(Roles = "Provider")]
        [HttpPost("AddProject")]
        public async Task<IActionResult> AddProject([FromBody] ProjectCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var project = new Project
            {
                UserId = currentUserId,
                Images = dto.Images,
                Description = dto.Description,
                UploadDate = DateTime.Now
            };
            await _unitOfWork.Projects.AddAsync(project);
            await _unitOfWork.SaveAsync();
            return Ok(new
            {
                Message = "Project Added Successfully",
                Data = new
                {
                    project.Id,
                    project.Images,
                    project.Description,
                    project.UploadDate,
                }
            });

        }
        [Authorize(Roles = "Provider")]
        [HttpPut("Update/id")]
        public async Task<IActionResult> UpdateProject(int id, [FromBody] ProjectCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var project = await _unitOfWork.Projects.GetByIdAsync(id);
            if (project == null || project.UserId != currentUserId)
                return NotFound("Project not found");
            project.Images = dto.Images;
            project.Description = dto.Description;
            _unitOfWork.Projects.Update(project);
            await _unitOfWork.SaveAsync();
            return Ok("Project Updated Successfully");

        }
        [Authorize(Roles = "Admin,Provider")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProject(int id)
        {
            var role = User.FindFirstValue(ClaimTypes.Role);
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var project = await _unitOfWork.Projects.GetByIdAsync(id);
            if (project == null)
                return NotFound("Project not found");
            if (role == "Provider" && project.UserId != currentUserId)
                return Forbid("You are not authorized to delete this project");
            _unitOfWork.Projects.Delete(project);
            await _unitOfWork.SaveAsync();
            return Ok("Project deleted successfully");
        }

    }

}
