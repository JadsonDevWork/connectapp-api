using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConnectApp.Domains.Auths
{
    public class SignUpResult
    {
        public Guid AccountId { get; set; }
        public string Cnpj { get; set; } = string.Empty;
        public string AccountName { get; set; } = string.Empty;
        public Guid UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Login { get; set; } = string.Empty;

        public int Code { get; set; }
    }
}
