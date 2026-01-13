using Microsoft.AspNetCore.Mvc;

namespace MyWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MyApiController : ControllerBase
    {
        // GET api/MyApi/hello
        [HttpGet("hello")]
        public IActionResult Hello()
        {
            return Ok("Hello from My API!");
        }

        // GET api/MyApi/data/5
        [HttpGet("data/{id}")]
        public IActionResult GetData(int id)
        {
            // Replace with your existing logic
            var result = $"You requested ID: {id}";
            return Ok(result);
        }
    }
}
