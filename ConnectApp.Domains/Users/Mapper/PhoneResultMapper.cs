using ConnectApp.Domains.Users.Results;
using ConnectApp.Domains.Users.Telefones;

namespace ConnectApp.Domains.Users.Mapper
{
    public static class PhoneResultMapper
    {
        public static PhoneResult ToResult(Phone phone)
        {
            return new PhoneResult
            {
                Id = phone.Id,
                DDD = phone.DDD,
                Number = phone.Number,
                IsPrimary = phone.IsPrimary,
                IsWhatsApp = phone.IsWhatsApp,
                Note = phone.Note
            };
        }
    }
}
