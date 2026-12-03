using ConnectApp.Domains.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConnectApp.Domains.Auths
{
    public interface IAuthRepository
    {
        Task<bool> GetByUsernameAsync(string login);
        Task<User?> GetByUserAsync(string accessKey);
    }
}