using Credential;

namespace ConnectApp.Domains.Accounts
{
    public partial class Account
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string CNPJ { get; set; }  
        public string Name { get; set; } 
        public string? TemaPadrao { get; set; }
        public string? UrlLogo { get; set; }
        public string? UrlIcone { get; set; }
        public string? UrlImagemLogin { get; set; }
        public string? UrlImagemDashboard { get; set; }
        public bool Ativa { get; set; }

        // Auditoria
        public DateTime CreationDate { get; set; } = DateTime.UtcNow;
        public Guid? CreationUserId { get; set; }
        public string? CreationUserName { get; set; } 

        public DateTime? ChangeDate { get; set; }
        public Guid? ChangeUserId { get; set; }
        public string? ChangeUserName { get; set; }

        public DateTime? ExclusionDate { get; set; }
        public Guid? ExclusionUserId { get; set; }
        public string? ExclusionUserName { get; set; }
        public bool RecordStatus { get; set; }

        public Account() { }

        public static Account Create(AccountParams @params, Credentials credentials)
        {
            Validate(@params);

            return new Account
            {
                Id = Guid.NewGuid(),
                Name = @params.Name.Trim(),
                CNPJ = @params.CNPJ,
                TemaPadrao = @params.TemaPadrao,
                UrlLogo = @params.UrlLogo,
                UrlIcone = @params.UrlIcone,
                UrlImagemLogin = @params.UrlImagemLogin,
                UrlImagemDashboard = @params.UrlImagemDashboard,
                Ativa = true,
                CreationDate = DateTime.UtcNow,
                CreationUserId = credentials.UserId,
                CreationUserName = credentials.UserName!,
                RecordStatus = true
            };
        }
        public void Update(AccountParams @params, Credentials credentials)
        {
            if (string.IsNullOrWhiteSpace(@params.Name))
                throw new Exception("Nome da conta é obrigatório");

            Validate(@params);

            Name = @params.Name.Trim();
            CNPJ = @params.CNPJ;
            TemaPadrao = @params.TemaPadrao;
            UrlLogo = @params.UrlLogo;
            UrlIcone = @params.UrlIcone;
            UrlImagemLogin = @params.UrlImagemLogin;
            UrlImagemDashboard = @params.UrlImagemDashboard;
            RecordStatus = @params.RecorStatus;
            ChangeDate = DateTime.UtcNow;
            ChangeUserId = credentials.UserId;
            ChangeUserName = credentials.UserName;
        }
        public void Delete(Credentials credentials)
        {
            Ativa = false;
            RecordStatus = false;

            ExclusionDate = DateTime.UtcNow;
            ExclusionUserId = credentials.UserId;
            ExclusionUserName = credentials.UserName;
        }


        public static Account Register(AccountParams @params)
        {
            Validate(@params);
            return new Account
            {
                
                Name = @params.Name,
                CNPJ = @params.CNPJ,
                RecordStatus = true,
                CreationDate = DateTime.UtcNow,
                Ativa = true,
            };
        }


        private static void Validate(AccountParams @params)
        {
            if (string.IsNullOrWhiteSpace(@params.Name))
                throw new Exception("Nome da conta é obrigatório.");

            if (string.IsNullOrWhiteSpace(@params.CNPJ))
                throw new Exception("CNPJ é obrigatório.");
        }
    }
}
