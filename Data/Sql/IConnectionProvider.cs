using Microsoft.Data.SqlClient;

namespace Data.Sql
{
    public interface IConnectionProvider
    {
        SqlConnection GetConnection();
    }
}