using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SqlDataReaderShared
{
    public static class SqlDataReaderExtensions
    {

        public static Guid? GetNullableGuid(this SqlDataReader reader, string column)
        {
            var ordinal = reader.GetOrdinal(column);
            // Se o valor for DBNull, retorna null. Caso contrário, retorna o GUID.
            return reader.IsDBNull(ordinal) ? (Guid?)null : reader.GetGuid(ordinal);
        }
        public static bool? GetBool(this SqlDataReader reader, string column)
        {
            var ordinal = reader.GetOrdinal(column);
            // Se o valor for DBNull, retorna null. Caso contrário, retorna o Boolean.
            return reader.IsDBNull(ordinal) ? (bool?)null : reader.GetBoolean(ordinal);
        }
        // Local: SqlDataReaderShared/SqlDataReaderExtensions.cs
        public static Guid GetGuidValue(this SqlDataReader reader, string column)
        {
            var ordinal = reader.GetOrdinal(column);

            // Se o valor for nulo no banco, retorna um Guid vazio (0000...) em vez de estourar erro
            if (reader.IsDBNull(ordinal))
                return Guid.Empty;

            return reader.GetGuid(ordinal);
        }
        public static Guid GetGuidValue2(this SqlDataReader reader, string column)
        {
            return reader.GetGuid(reader.GetOrdinal(column)); // Isso estoura se for NULL
        }

        public static int? GetNullableInt(this SqlDataReader reader, string column)
        {
            var ordinal = reader.GetOrdinal(column);
            // Se o valor for DBNull, retorna null. Caso contrário, retorna o Int32.
            return reader.IsDBNull(ordinal) ? (int?)null : reader.GetInt32(ordinal);
        }

        public static short GetShortValue(this SqlDataReader reader, string column)
        {
            var ordinal = reader.GetOrdinal(column);
            // Assume que o valor não é DBNull. Se for, causará um erro.
            // Use com colunas NOT NULL no DB.
            return reader.GetInt16(ordinal);
        }

        public static int GetIntValue(this SqlDataReader reader, string column)
        {
            var ordinal = reader.GetOrdinal(column);
            // Assume que o valor não é DBNull. Se for, causará um erro.
            // Use com colunas NOT NULL no DB.
            return reader.GetInt32(ordinal);
        }

        public static DateTime? GetNullableDateTime(this SqlDataReader reader, string column)
        {
            var ordinal = reader.GetOrdinal(column);
            // Se o valor for DBNull, retorna null. Caso contrário, retorna o DateTime.
            return reader.IsDBNull(ordinal) ? (DateTime?)null : reader.GetDateTime(ordinal);
        }

        public static string? GetNullableString(this SqlDataReader reader, string column)
        {
            var ordinal = reader.GetOrdinal(column);
            // Se o valor for DBNull, retorna null. Caso contrário, retorna a string.
            return reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
        }

        public static string GetStringValue(this SqlDataReader reader, string column)
        {
            var ordinal = reader.GetOrdinal(column);
            // Se o valor for DBNull, retorna string.Empty. Caso contrário, retorna a string.
            return reader.IsDBNull(ordinal) ? string.Empty : reader.GetString(ordinal);
        }
    }

}