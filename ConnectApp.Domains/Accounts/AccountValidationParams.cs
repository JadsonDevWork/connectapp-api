using Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConnectApp.Domains.Accounts
{
    public partial class Account
    {
        public static class AccountValidationParams
        {
            private static readonly Guid SystemUserId = Guid.Parse("00000000-0000-0000-0000-000000000000");
            private const int AccountNameMinLength = 2;

            private const int AccountNameMaxLength = 100;
            private const int UserNameMaxLength = 100;
            private const int TemaMaxLength = 50;
            private const int UrlMaxLength = 500;
            private static readonly string[] TemasPermitidos = ["default", "dark", "light", "blue", "green"];
            //private const int AccountNameMinLength = 2;
            //private const int AccountNameMaxLength = 100;
            //private static readonly string[] TemasPermitidos = { "default", "dark", "light" };

            //public static void ValidateAccountName(string name) { }
            //public static void ValidateUserId(Guid userId) { }
            //public static void ValidateCNPJ(string cnpj) {  }
            //public static string FormatCNPJ(string cnpj) {  }
            //public static string ValidateAndFormatTema(string? tema) {  }
            //public static string FormatUserName(string? name) 
            //{ 
            //    return name.ToString();
            //}

            private static Guid GenerateValidAccountId()
            {
                var accountId = Guid.NewGuid();
                while (accountId == Guid.Empty)
                    accountId = Guid.NewGuid();
                return accountId;
            }


            public static void ValidateAccountName(string name)
            {
                if (string.IsNullOrWhiteSpace(name) || name.Length < 2)
                    throw new ArgumentException("Nome inválido");
            }

            public static void ValidateUserId(Guid userId)
            {
                if (userId == Guid.Empty)
                    throw new ArgumentException("Usuário inválido");
            }

            public static void ValidateCNPJ(string cnpj)
            {
                if (string.IsNullOrWhiteSpace(cnpj))
                    throw new ArgumentException("CNPJ obrigatório");
            }

            public static string FormatCNPJ(string cnpj) => cnpj.Trim();

            public static string ValidateAndFormatTema(string? tema)
            {
                if (string.IsNullOrWhiteSpace(tema))
                    return "default";

                if (!TemasPermitidos.Contains(tema))
                    throw new ArgumentException("Tema inválido");

                return tema;
            }

            public static string FormatUserName(string? name)
                => string.IsNullOrWhiteSpace(name) ? "Sistema" : name.Trim();

            public static void ValidateAccountName2(string Name)
            {
                if (string.IsNullOrWhiteSpace(Name))
                    throw new ArgumentException("O nome da conta é obrigatório.", nameof(Name));

                var VerifyAccountName = Name.Trim();

                if (VerifyAccountName.Length < AccountNameMinLength)
                    throw new ArgumentException($"O nome da conta deve ter pelo menos {AccountNameMinLength} caracteres.", nameof(Name));

                if (VerifyAccountName.Length > AccountNameMaxLength)
                    throw new ArgumentException($"O nome da conta não pode exceder {AccountNameMaxLength} caracteres.", nameof(Name));
            }

            private static void ValidateUserId(Guid userId, string paramName)
            {
                if (userId == Guid.Empty)
                    throw new ArgumentException($"O ID do usuário ({paramName}) é obrigatório.", paramName);
            }

            private static string ValidateAndFormatTemaPadrao(string? temaPadrao)
            {
                if (string.IsNullOrWhiteSpace(temaPadrao))
                    return "default";

                var ToCheckTema = temaPadrao.Trim();

                if (ToCheckTema.Length > TemaMaxLength)
                    throw new ArgumentException($"O tema padrão não pode exceder {TemaMaxLength} caracteres.", nameof(temaPadrao));

                if (!TemasPermitidos.Contains(ToCheckTema.ToLower()))
                    throw new ArgumentException($"Tema '{ToCheckTema}' não é suportado.", nameof(temaPadrao));

                return ToCheckTema;
            }

            //private static string? ValidateAndFormatUrl(string? url)
            //{
            //    if (string.IsNullOrWhiteSpace(url))
            //        return null;

            //    var trimmedUrl = url.Trim();

            //    if (trimmedUrl.Length > UrlMaxLength)
            //        throw new ArgumentException($"A URL não pode exceder {UrlMaxLength} caracteres.");

            //    if (!Uri.TryCreate(trimmedUrl, UriKind.Absolute, out var uriResult) ||
            //        (uriResult.Scheme != Uri.UriSchemeHttp && uriResult.Scheme != Uri.UriSchemeHttps))
            //        throw new ArgumentException("A URL deve ser válida (http ou https).");

            //    return trimmedUrl;
            //}

            private static string FormatUserName2(string? userName)
            {
                return string.IsNullOrWhiteSpace(userName) ? "Sistema" : userName.Trim();
            }



            public static bool IsValidAccountName(string accountName)
            {
                try
                {
                    ValidateAccountName(accountName);
                    return true;
                }
                catch
                {
                    return false;
                }
            }

            public static bool IsValidTema(string tema)
            {
                try
                {
                    ValidateAndFormatTemaPadrao(tema);
                    return true;
                }
                catch
                {
                    return false;
                }
            }

            //public static bool IsValidUrl(string url)
            //{
            //    try
            //    {
            //        ValidateAndFormatUrl(url);
            //        return true;
            //    }
            //    catch
            //    {
            //        return false;
            //    }
            //}

            public static string[] GetTemasPermitidos() => TemasPermitidos;

            private static void ValidateCNPJ2(string cnpj)
            {
                if (string.IsNullOrWhiteSpace(cnpj))
                    throw new ArgumentException("CNPJ é obrigatório.", nameof(cnpj));

                if (!Validation.CNPJValido(cnpj))
                    throw new ArgumentException("CNPJ inválido.", nameof(cnpj));
            }

            private static string FormatCNPJ2(string cnpj)
            {
                return Validation.LimparCNPJ(cnpj); // Retorna apenas números
            }

        }
    }
}

