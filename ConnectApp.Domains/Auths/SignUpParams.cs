using ConnectApp.Domains.Accounts;
using ConnectApp.Domains.Users;
using ConnectApp.Domains.Users.EnderecoEletronico;
using ConnectApp.Domains.Users.Enderecos;
using ConnectApp.Domains.Users.Telefones;

namespace ConnectApp.Domains.Auths
{
    public class SignUpParams
    {
        public AccountParams AccountParams { get; set; }
        public UserParams UserParams { get; set; }
        public void Validate()
        {          
            if (string.IsNullOrWhiteSpace(AccountParams.CNPJ))
                throw new ArgumentException("CNPJ da conta é obrigatório.");

            if (string.IsNullOrWhiteSpace(AccountParams.Name))
                throw new ArgumentException("Nome da conta é obrigatório.");

            if (string.IsNullOrWhiteSpace(UserParams.Name))
                throw new ArgumentException("Nome do usuário é obrigatório.");

            if (string.IsNullOrWhiteSpace(UserParams.CPF))
                throw new ArgumentException("CPF do usuário é obrigatório.");

            if (string.IsNullOrWhiteSpace(UserParams.AccessKey))
                throw new ArgumentException("AccessKey é obrigatória.");

            if (string.IsNullOrWhiteSpace(UserParams.Password))
                throw new ArgumentException("Password é obrigatória.");
        }
        public SignUpParams() { }
    }
}
