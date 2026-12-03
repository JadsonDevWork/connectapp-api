using ConnectApp.Domains.Users.EnderecoEletronico;
using ConnectApp.Domains.Users.Results;

namespace ConnectApp.Domains.Users.Mapper
{
    public static class EmailResultMapper
    {
        public static EmailResult ToEmailParams(Email email)
        {
            if (email == null) return null!;
            return new EmailResult
            {
                Id = email.Id,
                EmailAddress = email.EmailAddress,
                IsPrimary = email.IsPrimary,
                Note = email.Note

            };
        }
    }
}
