using Credential;
using Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ConnectApp.Domains.Users.Enderecos
{
    public class Address
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        //public string EnderecoCompleto { get; set; } = "{Tipo} - { Street} - {Number} - {Complement} - {District} - {City} - {State} - {Country} - {ZipCode}";
        public string EnderecoCompleto { get; set; }
        public string? Type { get; set; }
        public string Street { get; set; }
        public string? Number { get; set; }
        public string? Complement { get; set; }
        public string District { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string ZipCode { get; set; }
        public bool IsPrimary { get; set; }
        public bool RecordStatus { get; set; }


        // Audit
        public Guid AccountId { get; set; }
        public string AccountName { get; set; }
        public DateTime CreationDate { get; set; } = DateTime.Now;
        public Guid CreationUserId { get; set; }
        public string CreationUserName { get; set; }
        public DateTime? ChangeDate { get; set; }
        public Guid? ChangeUserId { get; set; }
        public string? ChangeUserName { get; set; }
        public DateTime? ExclusionDate { get; set; }
        public Guid? ExclusionUserId { get; set; }
        public string? ExclusionUserName { get; set; }



        public Address() { }

        public static Address Create(AddressParams addressParams, Credentials credentials)
        {
            ValidateAddress(addressParams);

            var address = new Address
            {
                Id = Guid.NewGuid(),
                Type = addressParams.Type,
                Street = addressParams.Street.Trim(),
                Number = addressParams.Number?.Trim(),
                Complement = addressParams.Complement?.Trim(),
                District = addressParams.District.Trim(),
                City = addressParams.City.Trim(),
                State = addressParams.State.Trim().ToUpper(),
                ZipCode = FormatZipCode(addressParams.ZipCode),
                Country = addressParams.Country?.Trim() ?? "Brasil",
                EnderecoCompleto = GenerateCompleteAddress(addressParams),
                IsPrimary = addressParams.IsPrimary,
                RecordStatus = true,
                AccountId = credentials.AccountId,
                AccountName = credentials.AccountName
            };

            address.SetCredential(credentials);
            return address;
        }


        public void Update(AddressParams @params, Credentials credentials)
        {
            if (@params == null)
                throw new Exception(nameof(@params));

            if (credentials == null)
                throw new Exception(nameof(credentials));

            ValidateAddress(@params);

            EnderecoCompleto = @params.EnderecoCompleto ?? GenerateCompleteAddress(@params);
            Type = @params.Type;
            Street = @params.Street.Trim();
            Number = @params.Number?.Trim();
            Complement = @params.Complement?.Trim();
            District = @params.District.Trim();
            City = @params.City.Trim();
            State = @params.State.Trim().ToUpper();
            Country = @params.Country?.Trim() ?? "Brasil";
            ZipCode = FormatZipCode(@params.ZipCode);
            IsPrimary = @params.IsPrimary;
            AccountId = credentials.AccountId;
            AccountName = credentials.AccountName ?? "System";
            

            SetChangeAudit(credentials);
        }

        // Método Validate




        private static void ValidateAddress(AddressParams @params)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(@params.Street))
                errors.Add("Rua é obrigatória");

            if (string.IsNullOrWhiteSpace(@params.District))
                errors.Add("Bairro é obrigatório");

            if (string.IsNullOrWhiteSpace(@params.City))
                errors.Add("Cidade é obrigatória");

            if (string.IsNullOrWhiteSpace(@params.State))
                errors.Add("Estado é obrigatório");

            if (string.IsNullOrWhiteSpace(@params.ZipCode))
                errors.Add("CEP é obrigatório");

            var validStates = new[] { "AC", "AL", "AP", "AM", "BA", "CE", "DF", "ES", "GO",
                             "MA", "MT", "MS", "MG", "PA", "PB", "PR", "PE", "PI",
                             "RJ", "RN", "RS", "RO", "RR", "SC", "SP", "SE", "TO" };

            if (!validStates.Contains(@params.State.Trim().ToUpper()))
                errors.Add($"Estado inválido: {@params.State}");

            if (!IsValidZipCode(@params.ZipCode))
                errors.Add($"CEP inválido: {@params.ZipCode}");

            if (errors.Count != 0)
                throw new Exception(string.Join("; ", errors));
        }

        private static bool IsValidZipCode(string zipCode)
        {
            if (string.IsNullOrWhiteSpace(zipCode))
                return false;

            
            var cleanZip = new string([.. zipCode.Where(char.IsDigit)]);

           
            return cleanZip.Length == 8;
        }

        private static string FormatZipCode(string zipCode)
        {
            if (string.IsNullOrWhiteSpace(zipCode))
                return string.Empty;

            var cleanZip = new string([..zipCode.Where(char.IsDigit)]);

            if (cleanZip.Length == 8)
                return $"{cleanZip[..5]}-{cleanZip[5..]}";

            return cleanZip;
        }

        private static string GenerateCompleteAddress(AddressParams @params)
        {
            var parts = new List<string>();

            if (!string.IsNullOrWhiteSpace(@params.Street))
                parts.Add(@params.Street);

            if (!string.IsNullOrWhiteSpace(@params.Number))
                parts.Add(@params.Number);

            if (!string.IsNullOrWhiteSpace(@params.Complement))
                parts.Add(@params.Complement);

            if (!string.IsNullOrWhiteSpace(@params.District))
                parts.Add(@params.District);

            if (!string.IsNullOrWhiteSpace(@params.City) && !string.IsNullOrWhiteSpace(@params.State))
                parts.Add($"{@params.City} / {@params.State}");

            if (!string.IsNullOrWhiteSpace(@params.ZipCode))
                parts.Add($"CEP: {FormatZipCode(@params.ZipCode)}");

            return string.Join(" - ", parts);
        }

























        private void SetChangeAudit(Credentials credentials)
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
            RecordStatus = true;
            CreationDate = DateTime.Now;
            CreationUserId = credentials.UserId;
            CreationUserName = credentials.UserName ?? "System";


            AccountId = credentials.AccountId;
            AccountName = credentials.AccountName ?? "System";
        }
       
        
        
        
        
        
        public void GetFull()
        {
            var sb = new StringBuilder();

            if (!string.IsNullOrWhiteSpace(this.Street))
            {
                sb.Append(this.Street.Trim());
                sb.Append(' ');
            }

            if (!string.IsNullOrWhiteSpace(this.Number))
            {
                sb.Append(this.Number.Trim());
                sb.Append(' ');
            }

            if (!string.IsNullOrWhiteSpace(this.Complement))
            {
                sb.Append(this.Complement.Trim());
                sb.Append(' ');
            }

            if (!string.IsNullOrWhiteSpace(this.District))
            {
                if (sb.Length > 0)
                    sb.Append(" - ");

                sb.Append(this.District.Trim());
                sb.Append(' ');
            }

            if (!string.IsNullOrWhiteSpace(this.City))
            {
                if (sb.Length > 0)
                    sb.Append(" - ");

                sb.Append(this.City.Trim());
                sb.Append(' ');
            }

            if (!string.IsNullOrWhiteSpace(this.State))
            {
                if (sb.Length > 0)
                    sb.Append(" / ");

                sb.Append(this.State.Trim());
                sb.Append(' ');
            }

            if (!string.IsNullOrWhiteSpace(this.ZipCode))
            {
                if (sb.Length > 0)
                    sb.Append(" - CEP:");

                sb.Append(NumberFunctions.GetLong(this.ZipCode).ToString("00000-000"));
            }

            this.EnderecoCompleto = sb
                .ToString()
                .Replace("  ", " ")
                .Replace("  ", " ")
                .Replace(";", "")
                .Trim();
        }
    }
}


/*  private void Validate(AddressParams @params)
        {
            if (string.IsNullOrWhiteSpace(@params.Street))
                throw new ArgumentException("A rua é obrigatória.", nameof(@params.Street));

            if (string.IsNullOrWhiteSpace(@params.City))
                throw new ArgumentException("A cidade é obrigatória.", nameof(@params.City));

            if (string.IsNullOrWhiteSpace(@params.State))
                throw new ArgumentException("O estado é obrigatório.", nameof(@params.State));

            if (string.IsNullOrWhiteSpace(@params.ZipCode))
                throw new ArgumentException("O CEP é obrigatório.", nameof(@params.ZipCode));

            // Valida formato do CEP (#####-### ou ########)
            var zipCodeRegex = new Regex(@"^\d{5}-?\d{3}$");
            if (!zipCodeRegex.IsMatch(@params.ZipCode))
                throw new ArgumentException("CEP inválido. Formato esperado: 00000-000 ou 00000000", nameof(@params.ZipCode));

            // Valida estado (2 letras)
            if (@params.State.Length != 2)
                throw new ArgumentException("Estado deve ter 2 caracteres (ex: SP, RJ).", nameof(@params.State));

            // Valida país (Brasil por padrão)
            if (string.IsNullOrWhiteSpace(Country))
                Country = "Brasil";
        }


/**/