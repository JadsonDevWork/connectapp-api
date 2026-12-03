using ConnectApp.Domains.Users.Telefones;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ConnectApp.Domains.Users.Enderecos
{
    public interface IAddressRepository
    {
        Task InsertListAsync(Guid guid, IList<Address> address, SqlConnection connectionProvider, SqlTransaction transaction);
        Task UpdateListAsync(IList<Address> address, SqlConnection connectionProvider, SqlTransaction transaction);
        Task<bool> CreateAsync(Guid guid, Address address);
        
    }
}
