using Credential;
using System.Diagnostics;

namespace ConnectApp.Domains.Users.Telefones
{
    public class Phone
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public int? Code { get; set; }
        public int DDD { get; set; }
        public long Number { get; set; }
        public string? Note { get; set; }
        public bool? IsPrimary { get; set; } 
        public bool? IsWhatsApp { get; set; } 
        public bool RecordStatus { get; set; } 
        // Audit
        public Guid AccountId { get; set; }
        public string AccountName { get; set; }
        public DateTime CreationDate { get; set; } 
        public Guid CreationUserId { get; set; }
        public string CreationUserName { get; set; }
        public DateTime? ChangeDate { get; set; }
        public Guid? ChangeUserId { get; set; }
        public string? ChangeUserName { get; set; }
        public DateTime? ExclusionDate { get; set; }
        public Guid? ExclusionUserId { get; set; }
        public string? ExclusionUserName { get; set; }

        public Phone() { }
        public static Phone Create(PhoneParams phoneParams, Credentials credentials)
        {            
           

            Validate(phoneParams.DDD, phoneParams.Number);


            var phone = new Phone
            {
                Id = Guid.NewGuid(),
                DDD = phoneParams.DDD,
                Number = phoneParams.Number,
                IsPrimary = phoneParams.IsPrimary,
                IsWhatsApp = phoneParams.IsWhatsApp,
                Note = phoneParams.Note,
                RecordStatus = true,
                CreationDate = DateTime.UtcNow,
                AccountId = credentials.AccountId,
                AccountName = credentials.AccountName ?? "System",
                CreationUserId = credentials.UserId,
                CreationUserName = credentials.UserName ?? "System"

            };
            phone.SetCredential(credentials);
            return phone;
        }



        public void Update(PhoneParams @params, Credentials credentials)
        {
            Validate(@params.DDD, @params.Number);
           
            DDD = @params.DDD;
            Number = @params.Number;
            IsPrimary = @params.IsPrimary;
            IsWhatsApp = @params.IsWhatsApp;
            Note = @params.Note;
            AccountId = credentials.AccountId;
            AccountName = credentials.AccountName;
            CreationUserId = credentials.UserId;
            CreationUserName = credentials.UserName;
            SetChangeAudit(credentials);
        }
        public void SetChangeAudit(Credentials credentials)
        {
            ChangeDate = DateTime.UtcNow;
            ChangeUserId = credentials.UserId;
            ChangeUserName = credentials.UserName;
        }

        public void Disable(Credentials credentials)
        {
            if (!RecordStatus)
                return;
            RecordStatus = false;
            ExclusionDate = DateTime.UtcNow;
            ExclusionUserId = credentials.UserId;
            ExclusionUserName = credentials.UserName;
        }

        public void SetCredential(Credentials credentials)
        {
            AccountId = credentials.AccountId;
            AccountName = credentials.AccountName ?? "System";
            CreationUserId = credentials.UserId;
            CreationUserName = credentials.UserName ?? "System";
        }

        private static void Validate(int ddd, long number)
        {
            if (ddd < 1 || ddd > 99)
                throw new Exception("DDD inválido.");

            if (number <= 0)
                throw new Exception("Número é obrigatório.");

            var numberStr = number.ToString();

            if (numberStr.Length < 8 || numberStr.Length > 9)
                throw new Exception("Número deve conter 8 ou 9 dígitos.");
        }

    }
}
























/*   private void ValidateNumber(PhoneParams phoneParams)
        {
            var telefoneString = phoneParams.Number.ToString();

            if (phoneParams.DDD <= 0 || phoneParams.DDD > 99)
            {
                throw new Exception("O DDD deve ser um número válido entre 1 e 99.");
            }

            if (string.IsNullOrWhiteSpace(telefoneString))
            {
                throw new Exception("Número de telefone é obrigatório.");
            }

            string numeroLimpo = new([.. telefoneString.Where(char.IsDigit)]);

            if (numeroLimpo.Length < 8 || numeroLimpo.Length > 9)
            {
                throw new Exception("Número de telefone é inválido. Deve conter 8 ou 9 dígitos.");
            }

            DDD = phoneParams.DDD;

            if (!long.TryParse(numeroLimpo, out long numeroConvertido))
            {
                throw new Exception("O número de telefone fornecido não é um número válido.");
            }

            Number = numeroConvertido;
        }*/