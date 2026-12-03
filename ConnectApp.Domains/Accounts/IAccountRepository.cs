namespace ConnectApp.Domains.Accounts
{
    public interface IAccountRepository
    {
        //---------------READ-----------------------
        Task<Account?> GetByIdAsync(Guid id);

        Task<List<Account>> GetAllAsync();


        //---------------CREATE----------------------
        Task<Account> CreateAsync(Account account);


        //---------------UPDATE-------------------
        Task<bool> UpdateAsync(Account account, Guid id);


        //---------------DELETE-------------------
        Task<bool> DeleteAsync(Guid id);
        Task<List<Account>> GetByCnpjAsync(string Cnpj);

    }

}
