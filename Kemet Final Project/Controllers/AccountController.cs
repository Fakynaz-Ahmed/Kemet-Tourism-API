using Kemet.BusinessLayer.Models;
using Kemet_Final_Project.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Kemet_Final_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {

        [HttpPost]
        public IActionResult Register(RegisterDTO user)
        {
            
            ApplicationUser user1 = new()
            {
                Email = user.Email,
                PasswordHash = user.Password,
                UserName = user.UserName
            };
            //db.users.add(user)
            return Ok(user);
        }
    }
}
