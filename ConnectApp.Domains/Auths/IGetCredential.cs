using ConnectApp.Domains.Users;
using Credential;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConnectApp.Domains.Auths
{
    public interface IGetCredential
    {

        Task<Credentials> GetAsync();
        Task<Guid> GetUserIdAsync();
        Task<Guid> GetAccountIdAsync();

        //Task<Guid> GetUserIdAsync();
        //Task<string> GetUserNameAsync();
        //Task<Guid> GetAccountIdAsync();
        //Task<string> GetAccountNameAsync();
        //Task<User?> GetUserAsync();

    }
}
