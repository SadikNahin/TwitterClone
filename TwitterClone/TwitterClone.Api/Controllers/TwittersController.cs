using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TwitterClone.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TwittersController : ControllerBase
    {

        private readonly IConfiguration _configuration;

        public TwittersController(IConfiguration configuration)
        {
            _configuration = configuration;
        }


        [HttpGet]
        public IActionResult GetTweets()
        {
            return Ok(new List<object>
            {
                new
                {
                    TweetId = Guid.NewGuid(),
                    TweetContent = "This is a tweet",
                },
                new
                {
                    TweetId = Guid.NewGuid(),
                    TweetContent = "This is another tweet",
                },
            });
        }






    }
}
