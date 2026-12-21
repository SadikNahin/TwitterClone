
using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;

namespace TwitterClone.Infrastructure.Auth
{
    public class JwtTokenService : ITokenService
    {
        public (string, DateOnly) GetToken(UserDto User)
        {

            //business logic to generate token and expiry date
            return (string.Empty, DateOnly.MinValue);
        }
    }
}
