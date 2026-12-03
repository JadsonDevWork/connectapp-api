using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConnectApp.Domains.Users.EnderecoEletronico
{
    public class EmailParams
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public int? Code { get; set; }
        public bool IsPrimary { get; set; }
        public string EnderecoEletronico { get; set; } 
        public string? Note { get; set; }              
        public bool RecordStatus { get; set; }
        public EmailParams() { }

    }
}
