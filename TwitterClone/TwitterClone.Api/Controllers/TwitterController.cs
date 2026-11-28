using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TwitterController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        public TwitterController(IConfiguration configuration)
        {
            _configuration = configuration;

        }

        //public void GetTweet()
        //{
        //    var connectionString = _configuration.GetValue<string>("Logging:Console:LogLevel:Default");
        //}




    }
}
