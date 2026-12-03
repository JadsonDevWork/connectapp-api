using Microsoft.Data.SqlClient;

namespace ConnectApp.Domains.Users
{
    public interface IUserRepository
    {
        //--------------Get------------------//
        Task<User?> GetUserByIdAsync(Guid id);
        Task<User?> GetUserByIdCredentials(Guid id);
        Task<IList<User>> GetAllUserAsync();
        Task<bool?> GetUserByAccessKeyAsync(string accessKey);
        Task<IList<User?>> GetUserByAccountId(Guid accountId);

        //--------------SetParams------------------//
        Task InsertByUserAsync(User user/*, SqlConnection connection, SqlTransaction transaction*/);

        Task<bool> InsertAsync(User user);

        //--------------Update------------------//
        Task<User?> UpdateUserAsync(User user);
        Task<bool> UpdateLastAcess(User user);
    }
}
