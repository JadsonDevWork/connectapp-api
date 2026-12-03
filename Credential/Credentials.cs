using System.Data;

namespace Credential
{
    public class Credentials
    {
        public Guid UserId { get; set; }
        public string? UserName { get; set; } = "";
        public Guid AccountId { get; set; }
        public string? AccountName { get; set; } = "";
        public List<string> Roles { get; set; } = [];

        public Credentials(
            Guid userId,
            string userName,
            Guid accountId,
            string accountName,
            IList<string> roles)
        {
            if (userId == Guid.Empty)
                throw new Exception("UserId inválido");

            UserId = userId;
            UserName = userName ?? "Sistema";
            AccountId = accountId;
            AccountName = accountName ?? string.Empty;
            Roles = roles?.ToList() ?? [];
        }

        public static Credentials System(Guid accountId, string accountName)
        {
            return new Credentials(
                userId: Guid.Parse("00000000-0000-0000-0000-000000000001"),
                userName: "System",
                accountId: accountId,
                accountName: accountName,
                roles: []
            );
        }
    }
}