using ConnectApp.Domains.Users.Results;
using Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConnectApp.Domains.Users
{
    public interface IUserService
    {
        Task<Result<UserResult>> CreateUserAsync(UserParams userParams);
        Task<Result<IList<UserResultList>>> GetAllUsersAsync();
        Task<Result<UserResult>> GetUserByIdAsync(Guid id);
        //Task<Result<IList<UserResult>>> GetByIdAsync(Guid id);
        Task<Result<UserResult>> UpdateUserByIdAsync(Guid id, UserParams userParams);
        Task<Result<bool>> DeleteUserByIdAsync(Guid id);
    }
}
