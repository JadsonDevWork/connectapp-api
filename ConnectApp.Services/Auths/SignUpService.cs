using ConnectApp.Domains.Accounts;
using ConnectApp.Domains.Auths;
using ConnectApp.Domains.Users;
using ConnectApp.Services.Results;
using Results;

namespace ConnectApp.Services.Auths
{
    public class SignUpService : ResultService
    {
        //private readonly IAccountRepository _accountRepository;
        //private readonly IUserRepository _userRepository;

        //public SignUpService(
        //    IAccountRepository accountRepository,
        //    IUserRepository userRepository)
        //{
        //    _accountRepository = accountRepository;
        //    _userRepository = userRepository;
        //}
        //public async Task<Result<bool>> SignUpAsync(AccountParams accountParams, UserParams userParams)
        //{
        //    try
        //    {
                

        //        // 1️⃣ Cria a conta (Domain)
        //        var account = Account.Register(accountParams);

        //        // 2️⃣ Persiste a conta
        //        await _accountRepository.CreateAsync(account);

        //        // 3️⃣ Cria o usuário já com AccountId
        //        var user = User.Register(account.Id,userParams);

        //        // 4️⃣ Persiste o usuário
        //        await _userRepository.CreateUserAsync(user);

        //        return Success(true);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Failure<bool>(ex.Message);
        //    }
        //}
    }
}
