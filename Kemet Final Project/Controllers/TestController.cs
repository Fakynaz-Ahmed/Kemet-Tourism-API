using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Kemet_Final_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            object newObj = new
            {
                Name = "ahmed",
                Age = 18
            };
            return Ok(newObj);
        }
    }
}
