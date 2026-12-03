namespace ConnectApp.Domains.Accounts
{
    public static class AccountResultMapper
    {
        public static AccountResult ToResult(this Account account)
        {
            return new AccountResult
            {
                Id = account.Id,
                CNPJ = account.CNPJ,
                Name = account.Name,
                Ativa = account.Ativa,
                TemaPadrao = account.TemaPadrao,
                CreationDate = account.CreationDate,
                CreationUserId = account.CreationUserId,
                CreationUserName = account.CreationUserName,
                ChangeDate = account.ChangeDate,
                ChangeUserId = account.ChangeUserId,
                ChangeUserName = account.ChangeUserName,
                RecordStatus = account.RecordStatus
            };
        }
        public static IList<AccountResult> ToResultList(this IList<Account> accounts)
            => [.. accounts.Select(a => a.ToResult())];
    }

}
