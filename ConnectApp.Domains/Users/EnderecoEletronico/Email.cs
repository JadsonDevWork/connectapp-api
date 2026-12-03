using ConnectApp.Domains.Users.Enderecos;
using Credential;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ConnectApp.Domains.Users.EnderecoEletronico
{
    public class Email
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public int? Code { get; set; }
        public bool IsPrimary { get; set; }
        public string EmailAddress { get; set; }
        public string? Note { get; set; }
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

        public Email() { }

        public static Email Create(EmailParams emailParams, Credentials credentials)
        {
            ValidateEmail(emailParams);

            var email = new Email
            {
                Id = Guid.NewGuid(),
                EmailAddress = emailParams.EnderecoEletronico.Trim(),
                IsPrimary = emailParams.IsPrimary,
                Note = emailParams.Note,
                RecordStatus = true,
                AccountId = credentials.AccountId,
                AccountName = credentials.AccountName ?? "System",
                CreationUserId = credentials.UserId,
                CreationUserName = credentials.UserName ?? "System"
            };

            email.SetCredential(credentials);
            return email;
        }
        
        public Email(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new Exception("Email é obrigatório.");
            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new Exception("Email inválido.");

            EmailAddress = email.Trim();
        }
        public void Update(EmailParams @params, Credentials credentials)
        {
            if (@params == null)
                throw new Exception(nameof(@params));

            if (credentials == null)
                throw new Exception(nameof(credentials));

            ValidateEmail(@params);

            EmailAddress = @params.EnderecoEletronico.Trim();
            IsPrimary = @params.IsPrimary;
            Note = @params.Note;
            AccountId = credentials.AccountId;
            AccountName = credentials.AccountName;
            CreationUserId = credentials.UserId;
            CreationUserName = credentials.UserName;

            SetChangeAudit(credentials);
        }
        public void SetCredential(Credentials credentials)
        {
            AccountId = credentials.AccountId;
            AccountName = credentials.AccountName ?? "System";
            CreationUserId = credentials.UserId;
            CreationUserName = credentials.UserName ?? "System";
            CreationDate = DateTime.UtcNow;
        }

        private void SetChangeAudit(Credentials credentials)
        {
            ChangeDate = DateTime.UtcNow;
            ChangeUserId = credentials.UserId;
            ChangeUserName = credentials.UserName ?? "System";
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

        public static void ValidateEmail(EmailParams emailParams)
        {
            // Valida EnderecoEletronico (obrigatório)
            if (string.IsNullOrWhiteSpace(emailParams.EnderecoEletronico))
                throw new ArgumentException("O endereço de email é obrigatório.", nameof(emailParams.EnderecoEletronico));

            // Valida formato do email
            if (!IsValidEmailFormat(emailParams.EnderecoEletronico))
                throw new ArgumentException($"O email '{emailParams.EnderecoEletronico}' não está em um formato válido.", nameof(emailParams.EnderecoEletronico));

            // Valida comprimento máximo
            if (emailParams.EnderecoEletronico.Length > 255)
                throw new ArgumentException("O email não pode ter mais de 255 caracteres.", nameof(emailParams.EnderecoEletronico));

            // Valida Note (se existir)
            if (!string.IsNullOrEmpty(emailParams.Note) && emailParams.Note.Length > 2000)
                throw new ArgumentException("A observação não pode ter mais de 2000 caracteres.", nameof(emailParams.Note));

            //// Valida Code (se existir)
            //if (emailParams.Code.HasValue && emailParams.Code.Value <= 0)
            //    throw new Exception("O código deve ser maior que zero.", nameof(emailParams.Code));
        }

        // Método auxiliar para validar formato de email
        private static bool IsValidEmailFormat(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                var mailAddress = new System.Net.Mail.MailAddress(email);
                return mailAddress.Address == email.Trim();
            }
            catch
            {
                return false;
            }
        }
    }
}
