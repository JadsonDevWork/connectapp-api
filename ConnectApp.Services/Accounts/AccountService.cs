using ConnectApp.Domains.Accounts;
using ConnectApp.Domains.Auths;
using ConnectApp.Services.Results;
using Credential;
using Results;

namespace ConnectApp.Services.Accounts
{
    public class AccountService : ResultService, IAccountService
    {
        private readonly IAccountRepository _repository;
        private readonly IGetCredential _credential;

        // private readonly ILogger<AccountService> _logger;

        public AccountService(IAccountRepository repository, IGetCredential getCredential)
        {
            _repository = repository;
            _credential = getCredential;
        }

        //--------------------------------SetParams ----------------------------------------------
        public async Task<Result<AccountResult>> CreateAccountAsync(AccountParams @params)
        {
            try
            {
                var credentials = await GetCredentialsAsync();

                var account = Account.Create(@params, credentials);

                await _repository.CreateAsync(account);

                return Success(account.ToResult());
            }
            catch (Exception ex)
            {
                return Failure<AccountResult>(ex.Message);
            }
        }


        //----------------------------------Get All Accounts ------------------------------------
        public async Task<Result<IList<AccountResult>>> GetAllAccountsAsync()
        {
            var accounts = await _repository.GetAllAsync();
            return Success(accounts.ToResultList());
        }

        //----------------------------------Update Account By Id -------------------------------
        public async Task<Result<AccountResult>> UpdateAccountByIdAsync(AccountParams @params, Guid id)
        {
            var account = await _repository.GetByIdAsync(id);
            if (account == null)
                return Failure<AccountResult>("Conta não encontrada");

            var credentials = await GetCredentialsAsync();
            if (credentials.AccountId != id)
                return Failure<AccountResult>("Você não tem permissão para acessar esta conta");

            account.Update(@params, credentials);

            await _repository.UpdateAsync(account, id);

            return Success(account.ToResult());
        }


        //----------------------------------Get Account By Id ---------------------------------
        public async Task<Result<AccountResult>> GetAccountByIdAsync(Guid id)
        {
            var credentials = await GetCredentialsAsync();
            try
            {
                var account = await _repository.GetByIdAsync(id);

                if (account == null)
                    return Failure<AccountResult>("Conta não encontrada.");

                if (credentials.AccountId != id)
                    return Failure<AccountResult>("Você não tem permissão para acessar esta conta");

                return Success(AccountResultMapper.ToResult(account), "Conta localizada com sucesso");
            }
            catch (Exception ex)
            {
                return Failure<AccountResult>($"Erro interno ao buscar conta: {ex.Message}");
            }
        }

        //----------------------------------Delete Account By Id -------------------------------
        public async Task<Result<AccountResult>> DeleteAccountByIdAsync(Guid id)
        {
            var account = await _repository.GetByIdAsync(id);
            if (account == null)
                return Failure<AccountResult>("Conta não encontrada");

            var credentials = await GetCredentialsAsync();

            if (credentials.AccountId != id)
                return Failure<AccountResult>("Você não tem permissão para acessar esta conta");

            account.Delete(credentials);

            await _repository.UpdateAsync(account, id);

            return Success(account.ToResult());
        }




        private Task<Credentials> GetCredentialsAsync() => _credential.GetAsync();

    }
}

