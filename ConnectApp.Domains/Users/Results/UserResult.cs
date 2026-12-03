using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConnectApp.Domains.Users.Results
{
    public class UserResult
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string CPF { get; set; } = string.Empty;
        public string AccessKey { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public IList<EmailResult> Emails { get; set; } = [];
        public IList<PhoneResult> Phones { get; set; } = [];
        public IList<AddressResult> Addresses { get; set; } = [];
        public string? Avatar { get; set; }
        public string? Note { get; set; }
        public bool RecordStatus { get; set; }
        public IList<string>? Roles { get; set; }
        public bool Erro { get; set; }
        public string? Message { get; set; }
        public UserResult() 
        { }

        public static IList<UserResult>ToSearchUsersList(IList<User> users)
        {
            if (users == null)
                return [];

            return [.. users.Select(ToSearchUser)];
        }

        public static UserResult ToSearchUser(User user)
        {
            return new UserResult
            {
                Id = user.Id,
                Name = user.Name,
                CPF = user.CPF ?? string.Empty,
                AccessKey = user.AccessKey,                
                Avatar = user.Avatar,
                Note = user.Note,
                RecordStatus = user.RecordStatus,
                

                // Mapeamento das listas
                Emails = user.Emails?.Select(e => new EmailResult
                {
                    Id = e.Id,
                    EmailAddress = e.EmailAddress,
                    IsPrimary = e.IsPrimary,
                    RecordStatus = e.RecordStatus,
                    Note = e.Note

                }).ToList() ?? [],

                Phones = user.Phones?.Select(p => new PhoneResult
                {
                    Id = p.Id,
                    DDD = p.DDD,
                    Number = p.Number,
                    IsPrimary = p.IsPrimary,
                    IsWhatsApp = p.IsWhatsApp,
                    RecordStatus = p.RecordStatus,
                    Note = p.Note
                }).ToList() ?? [],

                Addresses = user.Addresses?.Select(a => new AddressResult
                {
                    Id = a.Id,
                    EnderecoCompleto = a.EnderecoCompleto,
                    Type = a.Type,
                    Street = a.Street,
                    Number = a.Number,
                    Complement = a.Complement,
                    District = a.District,
                    City = a.City,
                    State = a.State,
                    Country = a.Country,
                    ZipCode = a.ZipCode,
                    IsPrimary = a.IsPrimary,
                    RecordStatus = a.RecordStatus
                   

                }).ToList() ?? []
            };
        }
    }
}
