using ConnectApp.Domains.Users.EnderecoEletronico;
using ConnectApp.Domains.Users.Enderecos;
using ConnectApp.Domains.Users.Telefones;

namespace ConnectApp.Domains.Users
{
    public class UserParams
    {
        public UserParams() { }
        
        public string Name { get; set; } = string.Empty;
        public string CPF { get; set; } = string.Empty;
        public string AccessKey { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string HasPass { get; set; } = string.Empty;
        public IList<EmailParams> Emails { get; set; } = [];
        public IList<PhoneParams> Phones { get; set; } = [];
        public IList<AddressParams> Addresses { get; set; } = [];
        public string? Avatar { get; set; }
        public string? Note { get; set; }
        public IList<string>? Roles { get; set; }
        public bool RecordStatus { get; set; }
    }
}
