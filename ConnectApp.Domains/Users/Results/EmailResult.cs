using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConnectApp.Domains.Users.Results
{
    public class EmailResult
    {
        public Guid Id { get; set; }
        public string EmailAddress { get; set; } = string.Empty;
        public bool IsPrimary { get; set; } = false;
        public string? Note { get; set; }
        public bool RecordStatus { get; set; }
    }
}
