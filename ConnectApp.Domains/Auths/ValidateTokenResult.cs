using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConnectApp.Domains.Auths
{
    public class ValidateTokenResult
    {

        public string Token { get; set; } = string.Empty;
        public DateTime? Expires { get; set; }
        public bool Error { get; set; }
        public string email { get; set; }
        public string?  avatar { get; set; }
        public string Message { get; set; } = string.Empty;
        public Guid? id { get; set; }
        public string name { get; set; } = string.Empty;
        public Guid? AccountId { get; set; }
        public string AccountName { get; set; } = string.Empty;
        public string status { get; set; } = string.Empty;


        public int Code { get; set; }

        public static ValidateTokenResult Success(ValidateTokenResult @params)
            => new()
            {
                Token = @params.Token,
                Expires = @params.Expires,
                Message = @params.Message,
                Error = false,
                id = @params.id,
                name = @params.name,
                email = @params.email,
                avatar=@params.avatar,
                status = @params.status,
                AccountId = @params.AccountId,
                AccountName = @params.AccountName
            };

        public static ValidateTokenResult Failure(string message, Guid? userId = null, string userName = "")
            => new()
            {
                Error = true,
                Message = message,
                id = userId,
                name = userName
            };


        public static ValidateTokenResult SignUpSuccess(string userName, string accountName, string message = "Cadastro realizado com sucesso")
            => new()
            {
                Error = false,
                Message = message,
                AccountName = accountName,
                name = userName
            };

        public static ValidateTokenResult Success(string message = "")
            => new()
            {

                Message = message,
                Error = false

            };
    }
}

