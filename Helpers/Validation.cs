namespace Helpers
{
    public static class Validation
    {
        public static bool IsNullOrEmptyGuid(Guid? guid)
        {
            return guid == null || guid == Guid.Empty;
        }

        public static bool CPFValido(string cpf)
        {
            if (string.IsNullOrWhiteSpace(cpf)) return false;

            cpf = new string([.. cpf.Where(char.IsDigit)]);

            if (cpf.Length != 11) return false;
            if (cpf.Distinct().Count() == 1) return false;

            int[] multiplicador1 = [10, 9, 8, 7, 6, 5, 4, 3, 2];
            int[] multiplicador2 = [11, 10, 9, 8, 7, 6, 5, 4, 3, 2];

            string tempCpf = cpf[..9];
            int soma = 0;

            for (int i = 0; i < 9; i++)
                soma += int.Parse(tempCpf[i].ToString()) * multiplicador1[i];

            int resto = soma % 11;
            resto = resto < 2 ? 0 : 11 - resto;

            string digito = resto.ToString();
            tempCpf += digito;

            soma = 0;
            for (int i = 0; i < 10; i++)
                soma += int.Parse(tempCpf[i].ToString()) * multiplicador2[i];

            resto = soma % 11;
            resto = resto < 2 ? 0 : 11 - resto;

            digito += resto.ToString();

            return cpf.EndsWith(digito);
        }

        public static bool CNPJValido(string cnpj)
        {
            if (string.IsNullOrWhiteSpace(cnpj))
                return false;

            cnpj = new string([.. cnpj.Where(char.IsDigit)]);

            if (cnpj.Length != 14)
                return false;

            // Verifica se todos os dígitos são iguais
            if (cnpj.Distinct().Count() == 1)
                return false;

            // Valida primeiro dígito verificador
            int[] multiplicador1 = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
            int soma = 0;

            for (int i = 0; i < 12; i++)
                soma += int.Parse(cnpj[i].ToString()) * multiplicador1[i];

            int resto = soma % 11;
            int digito1 = resto < 2 ? 0 : 11 - resto;

            if (int.Parse(cnpj[12].ToString()) != digito1)
                return false;

            // Valida segundo dígito verificador
            int[] multiplicador2 = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
            soma = 0;

            for (int i = 0; i < 13; i++)
                soma += int.Parse(cnpj[i].ToString()) * multiplicador2[i];

            resto = soma % 11;
            int digito2 = resto < 2 ? 0 : 11 - resto;

            return int.Parse(cnpj[13].ToString()) == digito2;
        }

        public static string LimparCNPJ(string cnpj)
        {
            if (string.IsNullOrWhiteSpace(cnpj))
                return string.Empty;

            return new string([.. cnpj.Where(char.IsDigit)]);
        }

        public static string FormatarCNPJ(string cnpj)
        {
            var cnpjLimpo = LimparCNPJ(cnpj);

            if (cnpjLimpo.Length != 14)
                return cnpj; // Retorna original se não tiver 14 dígitos

            return $"{cnpjLimpo[..2]}." +
                   $"{cnpjLimpo.Substring(2, 3)}." +
                   $"{cnpjLimpo.Substring(5, 3)}/" +
                   $"{cnpjLimpo.Substring(8, 4)}-" +
                   $"{cnpjLimpo.Substring(12, 2)}";
        }

        public static string LimparCPF(string cpf)
        {
            if (string.IsNullOrWhiteSpace(cpf))
                return string.Empty;

            return new string([..cpf.Where(char.IsDigit)]);
        }

        public static string FormatarCPF(string cpf)
        {
            var cpfLimpo = LimparCPF(cpf);

            if (cpfLimpo.Length != 11)
                return cpf; // Retorna original se não tiver 11 dígitos

            return $"{cpfLimpo[..3]}." +
                   $"{cpfLimpo.Substring(3, 3)}." +
                   $"{cpfLimpo.Substring(6, 3)}-" +
                   $"{cpfLimpo.Substring(9, 2)}";
        }

        public static bool EmailValido(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        public static bool IsValidPhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return false;
            var digits = new string([.. phoneNumber.Where(char.IsDigit)]);
            return digits.Length >= 8 && digits.Length <= 15;
        }
    }
}