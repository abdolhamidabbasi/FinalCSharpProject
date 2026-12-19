using Microsoft.AspNetCore.Mvc;

namespace MyWebApplication.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                success = true,
                message = "Bravoo! API is working!",
                date = DateTime.Now
            });
        }

        [HttpPost]
        public IActionResult Post([FromBody] TestRequest request)
        {
            return Ok(new
            {
                success = true,
                receivedMessage = request.Message
            });
        }
    }

    public class TestRequest
    {
        public string Message { get; set; }
    }
}
