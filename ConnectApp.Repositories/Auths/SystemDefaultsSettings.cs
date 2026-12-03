using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConnectApp.Repositories.Auths
{
    public class SystemDefaultsSettings
    {
        public Guid SystemUserId { get; set; }
        public string SystemUserName { get; set; } = string.Empty;
    }

}
