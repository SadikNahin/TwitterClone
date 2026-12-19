
using TwitterClone.Application.Dtos;

namespace TwitterClone.Application.Generics
{
    public class Response<TDto> where TDto : class
    {
        public bool success { get; set; }

        public TDto? data { get; set; }
    }


    public class Test()
    {
        public void Run()
        {
            var res = new Response<TweetDto>();
            res.success = true;
            res.data = new TweetDto()
            {

                Id = Guid.NewGuid(),
                UserId = Guid.NewGuid(),
                Content = "Hello World",
            };

            var user = res.data.UserId;

        }
    }
}
