using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConnectApp.Domains.Accounts
{
    public class AccountParams
    {
        
        public string CNPJ { get; set; }
        public string Name { get; set; } 
        public string? TemaPadrao { get; set; }
        public string? UrlLogo { get; set; }
        public string? UrlIcone { get; set; }
        public string? UrlImagemLogin { get; set; }
        public string? UrlImagemDashboard { get; set; }
        public bool RecorStatus { get; set; }
        
    }
}