using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConnectApp.Domains.Users.Results
{
    public class PhoneResult
    {
        public Guid Id { get; set; }
        public int DDD { get; set; }
        public long Number { get; set; }
        public bool? IsPrimary { get; set; } = false;
        public bool? IsWhatsApp { get; set; } = false;
        public string? Note { get; set; }
        public bool RecordStatus { get; set; }
    }
}
