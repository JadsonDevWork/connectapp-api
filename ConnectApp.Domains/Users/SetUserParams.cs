using ConnectApp.Domains.Users.EnderecoEletronico;
using ConnectApp.Domains.Users.Enderecos;
using ConnectApp.Domains.Users.Telefones;
using Credential;
using Helpers;

namespace ConnectApp.Domains.Users
{

    public partial class User
    {
        // =========================
        // FACTORIES (CREATE / REGISTER)
        // =========================

        public static User Create(Credentials credentials, UserParams @params)
        {
            ValidateForCreate(@params);

            var user = new User
            {
                Id = Guid.NewGuid(),
                Name = @params.Name.Trim(),
                CPF = NormalizeCpf(@params.CPF),
                AccessKey = @params.AccessKey.Trim(),
                Password = @params.HasPass, // Domain só aceita hash
                Phones = CreatePhones(@params, credentials),
                Addresses = CreateAddresses(@params, credentials),
                Emails = CreateEmails(@params, credentials)
            };

            user.SetCreationAudit(credentials);

            return user;
        }

        public static User Register(Guid accountId, string accountName, UserParams @params)
        {
            ValidateForRegister(@params);

            // Credenciais do sistema (não do usuário)
            var systemCredentials = Credentials.System(accountId, accountName);

            var user = new User
            {
                Id = Guid.NewGuid(),
                AccountId = accountId,
                AccountName = accountName,

                Name = @params.Name.Trim(),
                CPF = NormalizeCpf(@params.CPF),
                AccessKey = @params.AccessKey.Trim(),
                Password = @params.HasPass,

                TypeCode = 999,
                TypeName = "Register",
                ProfileCode = 1,
                ProfileName = "Acesso Total",
                StatusCode = 1,
                StatusName = "Ativo",
                Avatar = @params.Avatar ?? "",
                Note = @params.Note ?? "Cadastro via Formulário",

                RecordStatus = true,
                AccessCount = 0
            };

            user.Phones = CreatePhones(@params, systemCredentials);
            user.Addresses = CreateAddresses(@params, systemCredentials);
            user.Emails = CreateEmails(@params, systemCredentials);

            // auditoria correta: System
            user.SetCreationAudit(systemCredentials);

            return user;
        }

        // =========================
        // BEHAVIORS
        // =========================

        public void Update(UserParams @params, Credentials credentials)
        {
            ValidateForUpdate(@params);

            // PATCH-friendly: só altera o que veio
            ApplyChanges(@params);

            // Atualiza agregados apenas se veio no JSON
            if (@params.Phones is not null)
                UpdatePhones(@params.Phones, credentials);

            if (@params.Addresses is not null)
                UpdateAddresses(@params.Addresses, credentials);

            if (@params.Emails is not null)
                UpdateEmails(@params.Emails, credentials);

            SetChangeAudit(credentials);
        }

        public void Delete(Credentials credentials)
        {
            if (!RecordStatus)
                throw new Exception("Usuário já está excluído.");

            SetExclusionAudit(credentials);
        }

        // =========================
        // APPLY CHANGES (PATCH)
        // =========================

        public void ApplyChanges(UserParams p)
        {
            if (!string.IsNullOrWhiteSpace(p.Name) && p.Name != Name)
                Name = p.Name.Trim();

            if (!string.IsNullOrWhiteSpace(p.CPF))
            {
                var cpf = NormalizeCpf(p.CPF);
                if (cpf != CPF)
                    CPF = cpf;
            }

            if (!string.IsNullOrWhiteSpace(p.AccessKey) && p.AccessKey != AccessKey)
                AccessKey = p.AccessKey.Trim();

            // só aplica senha se veio hash
            if (!string.IsNullOrWhiteSpace(p.HasPass) && p.HasPass != Password)
                Password = p.HasPass;

            if (p.Avatar is not null && p.Avatar != Avatar)
                Avatar = p.Avatar;

            if (p.Note is not null && p.Note != Note)
                Note = p.Note;
        }

        // =========================
        // AUDIT
        // =========================

        private void SetCreationAudit(Credentials credentials)
        {
            CreationDate = DateTime.UtcNow;
            CreationUserId = credentials.UserId;
            CreationUserName = credentials.UserName ?? "System";

            AccountId = credentials.AccountId;
            AccountName = credentials.AccountName ?? string.Empty;

            RecordStatus = true;
            AccessCount = 0;
        }

        private void SetChangeAudit(Credentials credentials)
        {
            ChangeDate = DateTime.UtcNow;
            ChangeUserId = credentials.UserId;
            ChangeUserName = credentials.UserName ?? "System";
        }

        private void SetExclusionAudit(Credentials credentials)
        {
            RecordStatus = false;
            ExclusionDate = DateTime.UtcNow;
            ExclusionUserId = credentials.UserId;
            ExclusionUserName = credentials.UserName ?? "System";
        }

        // =========================
        // CREATE LISTS
        // =========================

        private static List<Phone> CreatePhones(UserParams @params, Credentials credentials)
        {
            if (@params.Phones == null || !@params.Phones.Any())
                return [];

            return [.. @params.Phones.Select(p => Phone.Create(p, credentials))];
        }

        private static List<Address> CreateAddresses(UserParams @params, Credentials credentials)
        {
            if (@params.Addresses == null || !@params.Addresses.Any())
                return [];

            return [.. @params.Addresses.Select(a => Address.Create(a, credentials))];
        }

        private static List<Email> CreateEmails(UserParams @params, Credentials credentials)
        {
            if (@params.Emails == null || !@params.Emails.Any())
                return [];

            return [.. @params.Emails.Select(e => Email.Create(e, credentials))];
        }

        // =========================
        // UPDATE LISTS (AGGREGATES)
        // =========================

        private void UpdateAddresses(IList<AddressParams>? addressParams, Credentials credentials)
        {
            if (addressParams == null)
                return;

            Addresses ??= [];

            foreach (var param in addressParams)
            {
                // CREATE
                if (param.Id == Guid.Empty)
                {
                    Addresses.Add(Address.Create(param, credentials));
                    continue;
                }

                var address = Addresses.FirstOrDefault(a => a.Id == param.Id);
                if (address == null)
                    continue;

                // EXPLICIT DISABLE
                if (param.RecordStatus == false)
                {
                    address.Disable(credentials);
                    continue;
                }

                // UPDATE
                address.Update(param, credentials);
            }
        }

        private void UpdateEmails(IList<EmailParams>? emailParams, Credentials credentials)
        {
            if (emailParams == null)
                return;

            Emails ??= [];

            foreach (var param in emailParams)
            {
                // CREATE
                if (param.Id == Guid.Empty)
                {
                    Emails.Add(Email.Create(param, credentials));
                    continue;
                }

                var email = Emails.FirstOrDefault(e => e.Id == param.Id);
                if (email == null)
                    continue;

                // EXPLICIT DISABLE
                if (param.RecordStatus == false)
                {
                    email.Disable(credentials);
                    continue;
                }

                // UPDATE
                email.Update(param, credentials);
            }
        }

        private void UpdatePhones(IList<PhoneParams>? phones, Credentials credentials)
        {
            if (phones == null)
                return;

            Phones ??= [];

            var phoneMap = Phones.ToDictionary(p => p.Id);

            foreach (var param in phones)
            {
                // CREATE
                if (param.Id == Guid.Empty)
                {
                    Phones.Add(Phone.Create(param, credentials));
                    continue;
                }

                if (!phoneMap.TryGetValue(param.Id, out var phone))
                    continue;

                // EXPLICIT DISABLE (igual Address/Email)
                if (param.RecordStatus == false)
                {
                    phone.Disable(credentials);
                    continue;
                }

                // UPDATE
                phone.Update(param, credentials);
            }
        }

        // =========================
        // VALIDATION
        // =========================

        private static void ValidateForCreate(UserParams @params)
        {
            Required(@params.Name, "Nome do usuário é obrigatório.");
            Required(@params.AccessKey, "AccessKey é obrigatório.");
            Required(@params.HasPass, "Senha inválida.");

            var cpf = NormalizeCpf(@params.CPF);
            Required(cpf, "CPF é obrigatório.");

            Validation.CPFValido(cpf);

            @params.CPF = cpf;
        }

        private static void ValidateForRegister(UserParams @params)
        {
            // mesmo padrão do Create
            ValidateForCreate(@params);
        }

        private static void ValidateForUpdate(UserParams @params)
        {
            Required(@params.Name, "Nome do usuário é obrigatório.");

            var cpf = NormalizeCpf(@params.CPF);
            Required(cpf, "CPF é obrigatório.");

            Validation.CPFValido(cpf);
        }

        private static string NormalizeCpf(string? cpf)
        {
            return cpf?
                .Replace(".", "")
                .Replace("-", "")
                .Trim() ?? "";
        }

        private static void Required(string? value, string message)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new Exception(message);
        }
    }


}













/*


public User Create(Guid accountId, UserParams @params)
{
    Validate(@params);

    return new User
    {
        Id = Guid.NewGuid(),
        AccountId = accountId,
        Name = @params.Name,
        CPF = @params.CPF,
        AccessKey = @params.AccessKey,
        Password = @params.Password,
        Phones = @params.Phones.Select(@params => new Phone()
        {
            DDD = @params.DDD,
            Number = @params.Number,
            IsPrimary = @params.IsPrimary,
            IsWhatsApp = @params.IsWhatsApp,
            Note = @params.Note,
            RecordStatus = true
        }).ToList() ?? [],

        Addresses = @params.Addresses?.Select(a => Address.Create(new AddressParams
        {
            UserId = this.Id,
            AccountId = accountId,
            UserName = @params.Name,
            AccountName = null,        // se existir, preencha
            Type = a.Type!,
            Street = a.Street,
            Number = a.Number!,
            Complement = a.Complement,
            District = a.District!,
            City = a.City!,
            State = a.State,
            ZipCode = a.ZipCode,
            Country = a.Country,
            IsPrimary = a.IsPrimary,
            RecordStatus = a.RecordStatus
        })).ToList() ?? [],



           Emails = @params.Emails?.Select(e => Email.Create(new EmailParams
           {

               Id = e.Id,
               EnderecoEletronico = e.EnderecoEletronico,
               IsPrimary = e.IsPrimary,
               Note = e.Note
            })).ToList() ?? []

    };
}

public static User Register(Guid accountId, UserParams @params)

{
    Validate(@params);

    return new User
    {
        Id = Guid.NewGuid(),
        AccountId = accountId,
        Name = @params.Name,
        CPF = @params.CPF,
        AccessKey = @params.AccessKey,
        Password = @params.Password,

        Phones = @params.Phones.Select(@params => Phone.Create( new PhoneParams
        {
             DDD = @params.DDD,
             Number = @params.Number,
             IsPrimary = @params.IsPrimary,
             IsWhatsApp = @params.IsWhatsApp,
             Note = @params.Note,

         })).ToList() ?? [],

        Addresses = @params.Addresses?.Select(a => Address.Create(new AddressParams
        {
            UserId = this.Id,
            AccountId = accountId,
            UserName = @params.Name,
            AccountName = null,        // se existir, preencha
            Type = a.Type!,
            Street = a.Street,
            Number = a.Number!,
            Complement = a.Complement,
            District = a.District!,
            City = a.City!,
            State = a.State,
            ZipCode = a.ZipCode,
            Country = a.Country,
            IsPrimary = a.IsPrimary,
            RecordStatus = a.RecordStatus
        })).ToList() ?? [],



        Emails = @params.Emails?.Select(e => Email.Create(new EmailParams
        {

            Id = e.Id,
            EnderecoEletronico = e.EnderecoEletronico,
            IsPrimary = e.IsPrimary,
            Note = e.Note
        })).ToList() ?? []

    };

}


public static User Update(UserParams @params)
{
    Validate(@params);
    return new User
    {                
        Name = @params.Name,
        CPF = @params.CPF,
        AccessKey = @params.AccessKey,
        Password = @params.Password,


    };
}
private static void Validate(UserParams @params)
{
    if (string.IsNullOrWhiteSpace(@params.Name))
        throw new ArgumentException("Nome do usuário é obrigatório.");

    if (string.IsNullOrWhiteSpace(@params.CPF))
        throw new ArgumentException("CPF é obrigatório.");

    if (string.IsNullOrWhiteSpace(@params.AccessKey))
        throw new ArgumentException("Email é obrigatório.");

    if (string.IsNullOrWhiteSpace(@params.Password))
        throw new ArgumentException("Senha é obrigatória.");
}



public void Delete(UserParams userParams,Credentials credentials)
{


    RecordStatus = false;

    ExclusionDate = DateTime.UtcNow;
    ExclusionUserId = credentials.UserId;
    ExclusionUserName = credentials.UserName;
}





















private void ValidateSinglePrimaryPhone()
{
    var primaryCount = Phones
.Where(@params => @params.RecordStatus == true)
.Count(@params => @params.RecordStatus == true && @params.IsPrimary == true);

    if (primaryCount > 1)
    {
        throw new Exception("Apenas um telefone pode ser marcado como principal.");
    }
    if (Phones.Count(@params => @params.RecordStatus == true && @params.IsPrimary == true) > 1)
        throw new Exception("Apenas um telefone pode ser principal.");
}
private void SyncEmails(IList<EmailParams> newEmails)
{
    if (newEmails == null)
        return;

    foreach (var existing in Emails)
    {
        if (!newEmails.Any(e => e.Id == existing.Id))
        {
            existing.RecordStatus = false;
        }
    }

    foreach (var e in newEmails)
    {
        var existing = Emails.FirstOrDefault(x => x.Id == e.Id);

        if (existing == null)
        {
            var email = Email.Create(
                e.Id,
                e.EnderecoEletronico,
                e.IsPrimary,
                e.Note
            );

            email.RecordStatus = true;
            Emails.Add(email);
        }
        //else
        //{
        //    existing.Update(
        //        e.EnderecoEletronico,
        //        e.IsPrimary,
        //        e.Note
        //    );
        //}
    }

    ValidateSinglePrimaryEmail();
}
private void ValidateSinglePrimaryEmail()
{
    if (Emails.Count(e => e.RecordStatus == true && e.IsPrimary == true) > 1)
        throw new Exception("Apenas um email pode ser principal.");
}
private void SyncAddresses(IList<AddressParams> newAddresses)
{
    if (newAddresses == null)
        return;

    foreach (var existing in Addresses)
    {
        if (!newAddresses.Any(a => a.Id == existing.Id))
        {
            existing.RecordStatus = false;
        }
    }

    foreach (var a in newAddresses)
    {
        var existing = Addresses.FirstOrDefault(x => x.Id == a.Id);

        if (existing == null)
        {
            Addresses.Add(Address.Create(
                a.Id,
                a.Type!,
                a.Street,
                a.Number!,
                a.Complement,
                a.District,
                a.City!,
                a.State,
                a.Country,
                a.ZipCode,
                a.IsPrimary,
                true
            ));
        }
        //else
        //{
        //    existing.Update(a);
        //}
    }
}




private void SyncPhones(IList<PhoneParams> newPhones)
{
    if (newPhones == null)
        return;


    foreach (var existing in Phones)
    {
        if (!newPhones.Any(@params => @params.Id == existing.Id))
        {
            existing.RecordStatus = false;
        }
    }

    foreach (var @params in newPhones)
    {
        var existing = Phones.FirstOrDefault(x => x.Id == @params.Id);

        if (existing == null)
        {
            Phones.Add(new Phone()
            {
                RecordStatus = true
            });
        }
        //else
        //{
        //    existing.Update();
        //}
    }

    ValidateSinglePrimaryPhone();
}

public static User Register(SignUpParams @params)
{


    if (string.IsNullOrWhiteSpace(@params.UserName))
        throw new Exception("Nome do usuário é obrigatório");

    if (string.IsNullOrWhiteSpace(@params.CPF))
        throw new Exception("CPF é obrigatório");

    if (string.IsNullOrWhiteSpace(@params.EmailLogin))
        throw new Exception("Email de login é obrigatório");

    if (string.IsNullOrWhiteSpace(@params.Password))
        throw new Exception("Password é obrigatória");

    return new User
    {
        Id = Guid.NewGuid(),

        Name = @params.UserName,
        CPF = @params.CPF,
        AccessKey = @params.EmailLogin,
        Password = @params.Password,
        CreationDate = DateTime.UtcNow
    };
}


}
}
/**/