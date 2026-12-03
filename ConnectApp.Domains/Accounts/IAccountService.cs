using Results;

namespace ConnectApp.Domains.Accounts
{
    public interface IAccountService
    {
        Task<Result<AccountResult>> CreateAccountAsync(AccountParams @params);
        Task<Result<IList<AccountResult>>> GetAllAccountsAsync();
        Task<Result<AccountResult>> GetAccountByIdAsync(Guid id);
        Task<Result<AccountResult>> UpdateAccountByIdAsync(AccountParams account, Guid id);

        Task<Result<AccountResult>> DeleteAccountByIdAsync(Guid id);
    }
}
