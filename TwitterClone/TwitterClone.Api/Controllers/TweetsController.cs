using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TwitterClone.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TweetsController : ControllerBase
    {
        public TweetsController()
        {
        }

        // GET /api/tweets?userId={userId}
        [HttpGet]
        public IActionResult GetTweets([FromQuery] Guid? userId)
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

        [HttpGet("{id}")]

        public IActionResult GetTweetById([FromRoute] Guid id)
        {
            return Ok(new
            {
                TweetId = id,
                userId= Guid.NewGuid(),
                Content = "This is a tweet"+ id.ToString(),
                CreatedAt = DateTime.UtcNow,
            });
        }

        [HttpPost]
public IActionResult CreatTweet()
        {
            return Ok(new
            {
                TweetId = Guid.NewGuid(),
                userId = Guid.NewGuid(),
                Content = "This is a tweet",
                CreatedAt = DateTime.UtcNow,
            });
        }

        [HttpPut("{id}")]
        public IActionResult UpdateTweet([FromRoute] Guid id)
        {
            return Ok(new
            {
                TweetId = id,
                userId = Guid.NewGuid(),
                Content = "This is a tweet",
                CreatedAt = DateTime.UtcNow,
            });
        }


        [HttpDelete("{id}")]
        public IActionResult DeleteTweet([FromRoute] Guid id)
        {
            return Ok(new
            {
                TweetId = id,
                Message = "Tweet deleted successfully"
            }); 
        }


    }
}
