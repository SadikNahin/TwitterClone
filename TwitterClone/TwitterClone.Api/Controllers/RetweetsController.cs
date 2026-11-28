using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TwitterClone.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RetweetsController : ControllerBase
    {

        public RetweetsController()
        {
        }



        [HttpGet]
        public IActionResult GetRetweets([FromQuery] Guid? userId, [FromQuery] Guid? tweetId)
        {
            return Ok(new List<object>
            {
                new
                {
                    RetweetId = Guid.NewGuid(),
                    TweetId = Guid.NewGuid(),
                    UserId = Guid.NewGuid(),
                    Comment="This is a retweet",
                    CreatedAt = DateTime.UtcNow,
                },
                new
                {
                    RetweetId = Guid.NewGuid(),
                    TweetId = Guid.NewGuid(),
                    UserId = Guid.NewGuid(),
                    Comment="This is another retweet",
                    CreatedAt = DateTime.UtcNow,
                },
            });
        }

        [HttpPut("{id}")]
        public IActionResult UpdateRetweet([FromRoute] Guid id)
        {
            return Ok(new
            {
                RetweetId = id,
                TweetId = Guid.NewGuid(),
                UserId = Guid.NewGuid(),
                Comment = "This is an updated retweet"+id.ToString(),
                CreatedAt = DateTime.UtcNow,
            });
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteRetweet([FromRoute] Guid id)
        {
            return Ok(new
            {
                RetweetId = id,
                Message = "Retweet deleted successfully"
            });
        }

    }
}
