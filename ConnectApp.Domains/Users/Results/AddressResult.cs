using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConnectApp.Domains.Users.Results
{
    public class AddressResult
    {
        public AddressResult() { }
        public Guid Id { get; set; } = Guid.NewGuid();
        public string? EnderecoCompleto { get; set; } 
        public string? Type { get; set; }
        public string Street { get; set; } 
        public string? Number { get; set; }
        public string? Complement { get; set; }
        public string District { get; set; } 
        public string City { get; set; }
        public string State { get; set; } 
        public string Country { get; set; } 
        public string ZipCode { get; set; } 
        public bool IsPrimary { get; set; }

        public bool RecordStatus { get; set; }

    }
}