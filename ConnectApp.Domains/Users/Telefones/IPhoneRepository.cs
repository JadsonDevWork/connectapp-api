using ConnectApp.Domains.Users.Telefones;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace ConnectApp.Domains.Users.Telefones
{
    public interface IPhoneRepository
    {

        Task CreateAsync(IList<Phone> phones, SqlConnection connection, SqlTransaction transaction);
        Task UpdateAsync(Phone phone);
        Task UpdateListAsync(IList<Phone> phones, SqlConnection connection, SqlTransaction transaction);
        
        Task DeleteByIdAsync(Guid phoneId, Phone phone);
        Task<Phone?> GetByIdAsync(Guid id);
        Task<IList<Phone>> GetByUserIdAsync(Guid userId);
    }
}
