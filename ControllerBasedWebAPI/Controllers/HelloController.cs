using Microsoft.AspNetCore.Mvc;

namespace ControllerBasedWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HelloController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Hej från Controller API!");
        }

        [HttpGet("{name}")]
        public IActionResult GetName(string name)
        {
            return Ok($"Hej {name}!");
        }

    }
}