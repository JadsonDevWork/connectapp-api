using ConnectApp.Domains.Users.EnderecoEletronico;
using ConnectApp.Domains.Users.Enderecos;
using ConnectApp.Domains.Users.Telefones;
using Data.Sql;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ConnectApp.Repositories.Users
{
    public class EmailRepository : IEmailRepository
    {
        private readonly IConnectionProvider _connectionProvider;

        public EmailRepository(IConnectionProvider connectionProvider)
        {
            _connectionProvider = connectionProvider;
        }

        public async Task<bool> CreateAsync(Guid guid, IList<Email> emails)
        {
            await using var cn = _connectionProvider.GetConnection();
            await cn.OpenAsync();
            using var transaction = cn.BeginTransaction();

            try
            {
                foreach (var email in emails)
                {
                    var query = new StringBuilder()

                        .AppendLine("INSERT INTO [JAYTECHAPPDB].[DBO].[Email]")
                        .AppendLine("  (")

                        .AppendLine("  [Id]")
                        .AppendLine(" ,[Endereco_Eletronico]")
                        .AppendLine(" ,[Note]")
                        .AppendLine(" ,[IsPrimary]")
                        .AppendLine(" ,[RecordStatus]")

                        .AppendLine(" ,[AccountId]")
                        .AppendLine(" ,[AccountName]")


                        .AppendLine(" ) ")
                        .AppendLine("VALUES ")
                        .AppendLine("  (")
                        .AppendLine("  @Id")
                        .AppendLine(" ,@EmailAddress")
                        .AppendLine(" ,@Note")
                        .AppendLine(" ,@IsPrimary")
                        .AppendLine(" ,@RecordStatus")

                        .AppendLine(" ,@AccountId")
                        .AppendLine(" ,@AccountName")


                        .AppendLine("  )");

                    await using var command = new SqlCommand(query.ToString(), cn, transaction);
                    SetCommand(guid, email, command);
                    await command.ExecuteNonQueryAsync();
                }
                await transaction.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                {
                    transaction.Rollback();
                    return false;
                    throw new Exception($"Erro ao salvar os Emais! {ex} ");
                }
            }
        }






        public async Task InsertListAsync(Guid userId, IList<Email> emails, SqlConnection connectionProvider, SqlTransaction transaction)
        {
            if (emails == null || emails.Count == 0)
                return;

            var query = new StringBuilder();
            var index = 0;

            query.AppendLine("INSERT INTO [JAYTECHAPPDB].[DBO].[Email]");

            query.AppendLine(QueryFull().ToString());

            query.AppendLine("VALUES ");
            try
            {
                foreach (var email in emails)
                {
                    var isLast = index == emails.Count - 1;

                    query.AppendLine("  (");
                    query.AppendLine($"     @Id{index},");
                    query.AppendLine($"     @EmailAddress{index},");
                    query.AppendLine($"     @Note{index},");
                    query.AppendLine($"     @IsPrimary{index},");
                    query.AppendLine($"     @RecordStatus{index},");

                    query.AppendLine($"     @AccountId{index},");
                    query.AppendLine($"     @AccountName{index},");

                    query.AppendLine($"     @CreationDate{index},");
                    query.AppendLine($"     @CreationUserId{index},");
                    query.AppendLine($"     @CreationUserName{index},");

                    query.AppendLine($"     @ChangeDate{index},");
                    query.AppendLine($"     @ChangeUserId{index},");
                    query.AppendLine($"     @ChangeUserName{index},");

                    query.AppendLine($"     @ExclusionDate{index},");
                    query.AppendLine($"     @ExclusionUserId{index},");
                    query.AppendLine($"     @ExclusionUserName{index}");

                    query.AppendLine(isLast ? ");" : "),");

                    index++;
                }
                await using var command = new SqlCommand(query.ToString(), connectionProvider, transaction);
                SetListCommand(emails, command);

                var result = await command.ExecuteNonQueryAsync();

            }
            catch (Exception ex)
            {
                throw new Exception("Número de registros inseridos não corresponde ao número de emails fornecidos.");
            }
        }
        public async Task UpdateListAsync(IList<Email> emails, SqlConnection connectionProvider, SqlTransaction transaction)
        {
            if (emails == null || emails.Count == 0)
                return;

            var query = new StringBuilder();
            var index = 0;
            foreach (var email in emails)
            {
                query.AppendLine("UPDATE [JAYTECHAPPDB].[DBO].[Email]");
                query.AppendLine("SET");

                query.AppendLine($"     [Endereco_Eletronico] = @EmailAddress{index}");
                query.AppendLine($"    ,[Note]                = @Note{index}");
                query.AppendLine($"    ,[IsPrimary]           = @IsPrimary{index}");
                query.AppendLine($"    ,[RecordStatus]        = @RecordStatus{index}");

                query.AppendLine($"    ,[AccountId]           = @AccountId{index}");
                query.AppendLine($"    ,[AccountName]         = @AccountName{index}");

                query.AppendLine($"    ,[ChangeDate]          = @ChangeDate{index}");
                query.AppendLine($"    ,[ChangeUserId]        = @ChangeUserId{index}");
                query.AppendLine($"    ,[ChangeUserName]      = @ChangeUserName{index}");

                query.AppendLine($"    ,[ExclusionDate]       = @ExclusionDate{index}");
                query.AppendLine($"    ,[ExclusionUserId]     = @ExclusionUserId{index}");
                query.AppendLine($"    ,[ExclusionUserName]   = @ExclusionUserName{index}");

                query.AppendLine($"WHERE [Id] = @Id{index};");
                query.AppendLine();

                index++;
            }

            

           

           

            try
            {

                await using var command = new SqlCommand(query.ToString(), connectionProvider, transaction);

                SetListCommand(emails, command);

                Console.WriteLine(query.ToString());
                var result = await command.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while creating the email.: {ex}");
            }
        }
        private static void SetCommand(Guid guid, Email email, SqlCommand command)
        {
            command.Parameters.Add(new SqlParameter($"@Id", email.Id));
            command.Parameters.Add(new SqlParameter($"@EmailAddress", email.EmailAddress));
            command.Parameters.Add(new SqlParameter($"@Note", email.Note));
            command.Parameters.Add(new SqlParameter($"@IsPrimary", email.IsPrimary));
            command.Parameters.Add(new SqlParameter($"@RecordStatus", email.RecordStatus));


            command.Parameters.Add(new SqlParameter($"@AccountId", email.AccountId));
            command.Parameters.Add(new SqlParameter($"@AccountName", email.AccountName));

            command.Parameters.Add(new SqlParameter($"@CreationDate", DateTime.UtcNow));
            command.Parameters.Add(new SqlParameter($"@CreationUserId", email.CreationUserId));
            command.Parameters.Add(new SqlParameter($"@CreationUserName", email.CreationUserName));


            command.Parameters.Add(new SqlParameter($"@ChangeDate", DBNull.Value));
            command.Parameters.Add(new SqlParameter($"@ChangeUserId", DBNull.Value));
            command.Parameters.Add(new SqlParameter($"@ChangeUserName", DBNull.Value));

            command.Parameters.Add(new SqlParameter($"@ExclusionDate", DBNull.Value));
            command.Parameters.Add(new SqlParameter($"@ExclusionUserId", DBNull.Value));
            command.Parameters.Add(new SqlParameter($"@ExclusionUserName", DBNull.Value));

        }
        private static void SetListCommand(IList<Email> emails, SqlCommand command)
        {
            var index = 0;
            foreach (var email in emails)
            {
                command.Parameters.Add(new SqlParameter($"@Id{index}", email.Id));
                command.Parameters.Add(new SqlParameter($"@EmailAddress{index}", email.EmailAddress));
                command.Parameters.Add(new SqlParameter($"@Note{index}", (object?)email.Note ?? DBNull.Value));
                command.Parameters.Add(new SqlParameter($"@IsPrimary{index}", email.IsPrimary));
                command.Parameters.Add(new SqlParameter($"@RecordStatus{index}", email.RecordStatus));

                command.Parameters.Add(new SqlParameter($"@AccountId{index}", email.AccountId));
                command.Parameters.Add(new SqlParameter($"@AccountName{index}", email.AccountName));

                command.Parameters.Add(new SqlParameter($"@CreationDate{index}", DateTime.UtcNow));
                command.Parameters.Add(new SqlParameter($"@CreationUserId{index}", email.CreationUserId));
                command.Parameters.Add(new SqlParameter($"@CreationUserName{index}", email.CreationUserName));


                command.Parameters.Add(new SqlParameter($"@ChangeDate{index}", DBNull.Value));
                command.Parameters.Add(new SqlParameter($"@ChangeUserId{index}", DBNull.Value));
                command.Parameters.Add(new SqlParameter($"@ChangeUserName{index}", DBNull.Value));

                command.Parameters.Add(new SqlParameter($"@ExclusionDate{index}", DBNull.Value));
                command.Parameters.Add(new SqlParameter($"@ExclusionUserId{index}", DBNull.Value));
                command.Parameters.Add(new SqlParameter($"@ExclusionUserName{index}", DBNull.Value));

                index++;
            }
        }
        private static StringBuilder QueryFull()
        {
            var query = new StringBuilder();
            query.AppendLine("  (");
            query.AppendLine("  [Id]");
            query.AppendLine(" ,[Endereco_Eletronico]");
            query.AppendLine(" ,[Note]");
            query.AppendLine(" ,[IsPrimary]");
            query.AppendLine(" ,[RecordStatus]");


            query.AppendLine(" ,[AccountId]");
            query.AppendLine(" ,[AccountName]");

            query.AppendLine(" ,[CreationDate]");
            query.AppendLine(" ,[CreationUserId]");
            query.AppendLine(" ,[CreationUserName]");

            query.AppendLine(" ,[ChangeDate]");
            query.AppendLine(" ,[ChangeUserId]");
            query.AppendLine(" ,[ChangeUserName]");

            query.AppendLine(" ,[ExclusionDate]");
            query.AppendLine(" ,[ExclusionUserId]");
            query.AppendLine(" ,[ExclusionUserName]");


            query.AppendLine(" ) ");

            return query;
        }
    }
}
