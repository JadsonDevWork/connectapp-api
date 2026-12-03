using ConnectApp.Domains.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ConnectApp.Domains.Auths.Tokens
{
    public interface IJwtTokenService
    {
        string GenerateToken(User user);
        ClaimsPrincipal ValidateToken(string token);


    }
}
