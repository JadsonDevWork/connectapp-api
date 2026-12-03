using ConnectApp.Domains.Users.Telefones;
using Microsoft.Data.SqlClient;
using System.Text;
using SqlDataReaderShared;
namespace ConnectApp.Repositories.Mappers.Users
{
    public class PhoneMapper
    {
        private static Phone MapPhone(SqlDataReader reader)
        {
            return new Phone
            {
                Id = reader.GetGuidValue("PhoneId"),
                DDD = reader.GetIntValue("DDD"),
                Number = reader.GetIntValue("Telefone"),
                IsPrimary = reader.GetBool("IsPrimary"),
                IsWhatsApp = reader.GetBool("IsWhatsApp"),
                RecordStatus = (bool)reader.GetBool("PhoneRecordStatus")
            };
        }
    }
}
