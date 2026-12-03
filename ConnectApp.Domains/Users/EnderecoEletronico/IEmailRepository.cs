using ConnectApp.Domains.Users.Telefones;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConnectApp.Domains.Users.EnderecoEletronico
{
    public interface IEmailRepository
    {
        Task<bool> CreateAsync(Guid guid, IList<Email> email);
        Task InsertListAsync(Guid userId, IList<Email> emails, SqlConnection connectionProvider, SqlTransaction transaction);
        Task UpdateListAsync(IList<Email> emails, SqlConnection connectionProvider, SqlTransaction transaction);
    }
}
