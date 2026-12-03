using ConnectApp.Domains.Users.EnderecoEletronico;
using ConnectApp.Domains.Users.Telefones;
using Data.Sql;
using Microsoft.Data.SqlClient;
using SqlDataReaderShared;
using System;
using System.Diagnostics;
using System.Text;

namespace ConnectApp.Repositories.Users
{
    public class PhoneRepository : IPhoneRepository
    {
        private readonly IConnectionProvider _connectionProvider;

        public PhoneRepository(IConnectionProvider connectionProvider)
        {
            _connectionProvider = connectionProvider;
        }


        public async Task CreateAsync(IList<Phone> phones, SqlConnection connection, SqlTransaction transaction)
        {
            if (phones == null || phones.Count == 0)
                return;

            var query = new StringBuilder();
            var index = 0;
            query.AppendLine("INSERT INTO [JAYTECHAPPDB].[DBO].[Phone]");
            query.AppendLine("(");
            query.AppendLine(QueryFull().ToString());

            query.AppendLine("    )    ");
            query.AppendLine("  VALUES  ");
            try
            {
                foreach (var phone in phones)
                {
                    var isLast = index == phones.Count - 1;

                    query.AppendLine("      (     ");

                    query.AppendLine($"     @Id{index},");
                    query.AppendLine($"     @DDD{index},");
                    query.AppendLine($"     @Telefone{index},");
                    query.AppendLine($"     @Note{index},");
                    query.AppendLine($"     @IsPrimary{index},");
                    query.AppendLine($"     @IsWhatsApp{index},");
                    query.AppendLine($"     @RecordStatus{index},");

                    query.AppendLine($"     @CreationDate{index},");
                    query.AppendLine($"     @CreationUserId{index},");
                    query.AppendLine($"     @CreationUserName{index},");

                    query.AppendLine($"     @ChangeDate{index},");
                    query.AppendLine($"     @ChangeUserId{index},");
                    query.AppendLine($"     @ChangeUserName{index},");
                    query.AppendLine($"     @ExclusionDate{index},");
                    query.AppendLine($"     @ExclusionUserId{index},");
                    query.AppendLine($"     @ExclusionUserName{index},");

                    query.AppendLine($"     @AccountId{index},");
                    query.AppendLine($"     @AccountName{index}");
                    query.AppendLine(isLast ? ");" : "),");

                    index++;
                }


                await using var command = new SqlCommand(query.ToString(), connection, transaction);
                SetListCommand(phones, command);

                var result = await command.ExecuteNonQueryAsync();
            }

            catch
            {
                throw new Exception("Quantidade de inserts diferente do esperado");
            }
        }


        public async Task UpdateListAsync(IList<Phone> phones, SqlConnection connectionProvider, SqlTransaction transaction)
        {
            
           
            var query = new StringBuilder();
            var index = 0;
            foreach (var phone in phones)
            {
                query.AppendLine("UPDATE [JAYTECHAPPDB].[DBO].[Phone]");
                query.AppendLine("SET");

                query.AppendLine($"     [DDD]               = @DDD{index}");
                query.AppendLine($"    ,[Telefone]          = @Telefone{index}");
                query.AppendLine($"    ,[Note]              = @Note{index}");
                query.AppendLine($"    ,[IsPrimary]         = @IsPrimary{index}");
                query.AppendLine($"    ,[IsWhatsApp]        = @IsWhatsApp{index}");
                query.AppendLine($"    ,[RecordStatus]      = @RecordStatus{index}");

                query.AppendLine($"    ,[AccountId]         = @AccountId{index}");
                query.AppendLine($"    ,[AccountName]       = @AccountName{index}");

                query.AppendLine($"    ,[ChangeDate]        = @ChangeDate{index}");
                query.AppendLine($"    ,[ChangeUserId]      = @ChangeUserId{index}");
                query.AppendLine($"    ,[ChangeUserName]    = @ChangeUserName{index}");

                query.AppendLine($"    ,[ExclusionDate]     = @ExclusionDate{index}");
                query.AppendLine($"    ,[ExclusionUserId]   = @ExclusionUserId{index}");
                query.AppendLine($"    ,[ExclusionUserName] = @ExclusionUserName{index}");

                query.AppendLine($"WHERE [Id] = @Id{index} ");


                query.AppendLine();

                index++;
            }

            try
            {

                await using var command = new SqlCommand(query.ToString(), connectionProvider, transaction);

                SetListCommand(phones, command);

                Console.WriteLine(query.ToString());
                var result = await command.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex}", ex);
            }
        }

        public async Task UpdateAsync(Phone phone)
        {
            await using var cn = _connectionProvider.GetConnection();
            await cn.OpenAsync();

            var query = new StringBuilder()
                   .AppendLine("UPDATE [dbo].[Phone]")
                   .AppendLine("    SET     ")
                   .AppendLine("    DDD = @DDD,")
                   .AppendLine("    Telefone = @Telefone,")
                   .AppendLine("    Note = @Note,")
                   .AppendLine("    IsPrimary = @IsPrimary,")
                   .AppendLine("    IsWhatsApp = @IsWhatsApp,")
                   .AppendLine("    RecordStatus = @RecordStatus,")

                   .AppendLine("    ChangeDate = @ChangeDate,")
                   .AppendLine("    ChangeUserId = @ChangeUserId,")
                   .AppendLine("    ChangeUserName = @ChangeUserName")
                   .AppendLine("    WHERE Id = @Id;");

            await using var cmd = new SqlCommand(query.ToString(), cn);


            SetCommand(phone, cmd);


            await cmd.ExecuteNonQueryAsync();
        }



        public async Task DeleteByIdAsync(Guid phoneId, Phone phone)
        {
            await using var cn = _connectionProvider.GetConnection();
            await cn.OpenAsync();

            var query = new StringBuilder()
                .AppendLine("UPDATE [dbo].[Phone]")
                .AppendLine("SET")
                .AppendLine("    [RecordStatus] = 0,")
                .AppendLine("    [ExclusionDate] = @ExclusionDate,")
                .AppendLine("    [ExclusionUserId] = @ExclusionUserId,")
                .AppendLine("    [ExclusionUserName] = @ExclusionUserName")
                .AppendLine("WHERE [Id] = @Id;");


            await using var cmd = new SqlCommand(query.ToString(), cn);


            cmd.Parameters.AddWithValue("@Id", phoneId);
            cmd.Parameters.AddWithValue("@ExclusionDate", DateTime.UtcNow);
            cmd.Parameters.AddWithValue("@ExclusionUserId", phone.ExclusionUserId);
            cmd.Parameters.AddWithValue("@ExclusionUserName", phone.ExclusionUserName);

            await cmd.ExecuteNonQueryAsync();
        }
        public async Task<Phone?> GetByIdAsync(Guid id)
        {
            await using var cn = _connectionProvider.GetConnection();
            await cn.OpenAsync();


            var query = new StringBuilder();
            query.AppendLine("SELECT [JAYTECHAPPDB].[DBO].[Phone]");

            query.AppendLine("    (");

            query.AppendLine(QueryFull().ToString());

            query.AppendLine("    )");

            query.AppendLine("   FROM [JAYTECHAPPDB].[DBO].[Phone]");
            query.AppendLine("   WHERE Id = @Id");
            query.AppendLine("   AND RecordStatus = 1 ;");


            await using var cmd = new SqlCommand(query.ToString(), cn);
            cmd.Parameters.AddWithValue("@Id", id);

            await using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return GetDataRecord(reader);

            }
            return null;
        }
        public async Task<IList<Phone>> GetByUserIdAsync(Guid userId)
        {
            var phones = new List<Phone>();
            var query = new StringBuilder();
            query.AppendLine("SELECT [JAYTECHAPPDB].[DBO].[Phone]");

            query.AppendLine("    (");

            QueryFull();

            query.AppendLine("    )");
            query.AppendLine("   FROM [JaytechAppDB].[dbo].[Phone]");

            query.AppendLine("   WHERE [CreationUserId] = @UserId");
            query.AppendLine("   AND RecordStatus = 1 ;");

            try
            {
                await using var cn = _connectionProvider.GetConnection();
                await cn.OpenAsync();
                await using var cmd = new SqlCommand(query.ToString(), cn);
                cmd.Parameters.AddWithValue("@UserId", userId);

                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    phones.Add(GetDataRecord(reader));
                }

                return phones;
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao obter os telefones do usuário: {ex.Message}", ex);
            }
        }

        private static Phone GetDataRecord(SqlDataReader reader)
        {
            return new Phone
            {
                Id = reader.GetGuid(reader.GetOrdinal("Id")),
                Code = reader.GetIntValue("Code"),
                DDD = reader.GetInt32(reader.GetOrdinal("DDD")),
                Number = reader.GetInt32(reader.GetOrdinal("Telefone")),
                Note = reader.GetString(reader.GetOrdinal("Note")),
                IsPrimary = reader.GetBoolean(reader.GetOrdinal("IsPrimary")),
                IsWhatsApp = reader.GetBoolean(reader.GetOrdinal("IsWhatsApp")),
                RecordStatus = reader.GetBoolean(reader.GetOrdinal("RecordStatus")),
                // -------- Auditoria --------

                CreationDate = reader.GetDateTime(reader.GetOrdinal("CreationDate")),
                CreationUserId = reader.GetGuid(reader.GetOrdinal("CreationUserId")),
                CreationUserName = reader.GetString(reader.GetOrdinal("CreationUserName")),

                ChangeDate = reader.IsDBNull(reader.GetOrdinal("ChangeDate")) ? null : reader.GetDateTime(reader.GetOrdinal("ChangeDate")),
                ChangeUserId = reader.IsDBNull(reader.GetOrdinal("ChangeUserId")) ? null : reader.GetGuid(reader.GetOrdinal("ChangeUserId")),
                ChangeUserName = reader.IsDBNull(reader.GetOrdinal("ChangeUserName")) ? null : reader.GetString(reader.GetOrdinal("ChangeUserName")),

                ExclusionDate = reader.IsDBNull(reader.GetOrdinal("ExclusionDate")) ? null : reader.GetDateTime(reader.GetOrdinal("ExclusionDate")),
                ExclusionUserId = reader.IsDBNull(reader.GetOrdinal("ExclusionUserId")) ? null : reader.GetGuid(reader.GetOrdinal("ExclusionUserId")),
                ExclusionUserName = reader.IsDBNull(reader.GetOrdinal("ExclusionUserName")) ? null : reader.GetString(reader.GetOrdinal("ExclusionUserName")),

                AccountId = reader.GetGuid(reader.GetOrdinal("AccountId")),
                AccountName = reader.GetString(reader.GetOrdinal("AccountName"))
            };
        }


        private static void SetCommand(Phone phone, SqlCommand command)
        {

            command.Parameters.Add(new SqlParameter($"@Id", phone.Id == Guid.Empty ? Guid.NewGuid() : phone.Id));
            command.Parameters.Add(new SqlParameter($"@DDD", phone.DDD));
            command.Parameters.Add(new SqlParameter($"@Telefone", phone.Number));

            command.Parameters.Add(new SqlParameter($"@Note", (object?)phone.Note ?? DBNull.Value));
            command.Parameters.Add(new SqlParameter($"@IsPrimary", phone.IsPrimary ?? false));
            command.Parameters.Add(new SqlParameter($"@IsWhatsApp", phone.IsWhatsApp ?? false));
            command.Parameters.Add(new SqlParameter($"@RecordStatus", phone.RecordStatus));

            command.Parameters.Add(new SqlParameter($"@CreationDate", DateTime.UtcNow));
            command.Parameters.Add(new SqlParameter($"@CreationUserId", phone.CreationUserId));
            command.Parameters.Add(new SqlParameter($"@CreationUserName", phone.CreationUserName));


            command.Parameters.Add(new SqlParameter($"@AccountId", phone.AccountId));
            command.Parameters.Add(new SqlParameter($"@AccountName", phone.AccountName));

            command.Parameters.Add(new SqlParameter($"@ChangeDate", DBNull.Value));
            command.Parameters.Add(new SqlParameter($"@ChangeUserId", DBNull.Value));
            command.Parameters.Add(new SqlParameter($"@ChangeUserName", DBNull.Value));

            command.Parameters.Add(new SqlParameter($"@ExclusionDate", DBNull.Value));
            command.Parameters.Add(new SqlParameter($"@ExclusionUserId", DBNull.Value));
            command.Parameters.Add(new SqlParameter($"@ExclusionUserName", DBNull.Value));


        }
        //private static void SetListCommand(IList<Phone> phones, SqlCommand command)
        //{
        //    var index = 0;

        //    foreach (var phone in phones)
        //    {
        //       command.Parameters.Add(new SqlParameter($"@Id{index}", phone.Id == Guid.Empty ? Guid.NewGuid() : phone.Id);
        //       command.Parameters.Add(new SqlParameter($"@DDD{index}", phone.DDD);
        //       command.Parameters.Add(new SqlParameter($"@Telefone{index}", phone.Number);

        //       command.Parameters.Add(new SqlParameter($"@Note{index}", (object?)phone.Note ?? DBNull.Value);
        //       command.Parameters.Add(new SqlParameter($"@IsPrimary{index}", phone.IsPrimary ?? false);
        //       command.Parameters.Add(new SqlParameter($"@IsWhatsApp{index}", phone.IsWhatsApp ?? false);
        //       command.Parameters.Add(new SqlParameter($"@RecordStatus{index}", phone.RecordStatus);

        //       command.Parameters.Add(new SqlParameter($"@CreationDate{index}", DateTime.UtcNow);
        //       command.Parameters.Add(new SqlParameter($"@CreationUserId{index}", phone.CreationUserId);
        //       command.Parameters.Add(new SqlParameter($"@CreationUserName{index}", phone.CreationUserName);

        //       command.Parameters.Add(new SqlParameter($"@AccountId{index}", phone.AccountId);
        //       command.Parameters.Add(new SqlParameter($"@AccountName{index}", phone.AccountName);

        //       command.Parameters.Add(new SqlParameter($"@ChangeDate{index}", DBNull.Value);
        //       command.Parameters.Add(new SqlParameter($"@ChangeUserId{index}", DBNull.Value);
        //       command.Parameters.Add(new SqlParameter($"@ChangeUserName{index}", DBNull.Value);

        //       command.Parameters.Add(new SqlParameter($"@ExclusionDate{index}", DBNull.Value);
        //       command.Parameters.Add(new SqlParameter($"@ExclusionUserId{index}", DBNull.Value);
        //       command.Parameters.Add(new SqlParameter($"@ExclusionUserName{index}", DBNull.Value);

        //        index++;
        //    }
        //}
        private static void SetListCommand(IList<Phone> phones, SqlCommand command)
        {
            for (int index = 0; index < phones.Count; index++)
            {
                var phone = phones[index];

                // Obter valores padrão para campos obrigatórios
                var accountId = phone.AccountId;
                var accountName = phone.AccountName ?? "Unknown";
                var changeDate = phone.ChangeDate ?? DateTime.UtcNow;
                var changeUserId = phone.ChangeUserId ?? Guid.Empty;
                var changeUserName = phone.ChangeUserName ?? "System";

                command.Parameters.Add(new SqlParameter($"@Id{index}", phone.Id == Guid.Empty ? Guid.NewGuid() : phone.Id));
                command.Parameters.Add(new SqlParameter($"@DDD{index}", phone.DDD));
                command.Parameters.Add(new SqlParameter($"@Telefone{index}", phone.Number));
                command.Parameters.Add(new SqlParameter($"@Note{index}", (object?)phone.Note ?? DBNull.Value));
                command.Parameters.Add(new SqlParameter($"@IsPrimary{index}", phone.IsPrimary ?? false));
                command.Parameters.Add(new SqlParameter($"@IsWhatsApp{index}", phone.IsWhatsApp ?? false));
                command.Parameters.Add(new SqlParameter($"@RecordStatus{index}", phone.RecordStatus));

                command.Parameters.Add(new SqlParameter($"@CreationDate{index}", DateTime.UtcNow));
                command.Parameters.Add(new SqlParameter($"@CreationUserId{index}", phone.CreationUserId));
                command.Parameters.Add(new SqlParameter($"@CreationUserName{index}", phone.CreationUserName));

                // PARÂMETROS OBRIGATÓRIOS PARA A QUERY - garantir que não sejam nulos
                command.Parameters.Add(new SqlParameter($"@AccountId{index}", accountId));
                command.Parameters.Add(new SqlParameter($"@AccountName{index}", accountName));
                command.Parameters.Add(new SqlParameter($"@ChangeDate{index}", changeDate));
                command.Parameters.Add(new SqlParameter($"@ChangeUserId{index}", changeUserId));
                command.Parameters.Add(new SqlParameter($"@ChangeUserName{index}", changeUserName));

                // Parâmetros que podem ser nulos
                command.Parameters.Add(new SqlParameter($"@ExclusionDate{index}", phone.ExclusionDate ?? (object)DBNull.Value));
                command.Parameters.Add(new SqlParameter($"@ExclusionUserId{index}", phone.ExclusionUserId ?? (object)DBNull.Value));
                command.Parameters.Add(new SqlParameter($"@ExclusionUserName{index}", phone.ExclusionUserName ?? (object)DBNull.Value));
            }
        }

        private static StringBuilder QueryFull()
        {

            var query = new StringBuilder();

            query.AppendLine(" [Id]");
            query.AppendLine(",[DDD]");
            query.AppendLine(",[Telefone]");
            query.AppendLine(",[Note]");
            query.AppendLine(",[IsPrimary]");
            query.AppendLine(",[IsWhatsApp]");
            query.AppendLine(",[RecordStatus]");

            query.AppendLine(",[CreationDate]");
            query.AppendLine(",[CreationUserId]");
            query.AppendLine(",[CreationUserName]");

            query.AppendLine(",[ChangeDate]");
            query.AppendLine(",[ChangeUserId]");
            query.AppendLine(",[ChangeUserName]");

            query.AppendLine(",[ExclusionDate]");
            query.AppendLine(",[ExclusionUserId]");
            query.AppendLine(",[ExclusionUserName]");

            query.AppendLine(",[AccountId]");
            query.AppendLine(",[AccountName]");

            return query;
        }


    }
}


















/*
public async Task<bool> InsertListAsync(Guid userId, IList<Phone> phones)
        {
            await using var cn = _connectionProvider.GetConnection();
            await cn.OpenAsync();

            using var transaction = cn.BeginTransaction();

            foreach (var phone in phones)
            {
                var query = new StringBuilder()
                    .AppendLine("INSERT INTO [dbo].[Phone]")
                    .AppendLine("(")
                    .AppendLine("    Id,")
                    .AppendLine("    DDD,")
                    .AppendLine("    Telefone,")
                    .AppendLine("    Note,")
                    .AppendLine("    IsPrimary,")
                    .AppendLine("    IsWhatsApp,")
                    .AppendLine("    RecordStatus,")
                    .AppendLine("    CreationDate,")
                    .AppendLine("    CreationUserId,")
                    .AppendLine("    CreationUserName,")
                    .AppendLine("    AccountId,")
                    .AppendLine("    AccountName")
                    .AppendLine(")")
                    .AppendLine("VALUES")
                    .AppendLine("(")
                    .AppendLine("    @Id,")
                    .AppendLine("    @DDD,")
                    .AppendLine("    @Telefone,")
                    .AppendLine("    @Note,")
                    .AppendLine("    @IsPrimary,")
                    .AppendLine("    @IsWhatsApp,")
                    .AppendLine("    @RecordStatus,")
                    .AppendLine("    @CreationDate,")
                    .AppendLine("    @CreationUserId,")
                    .AppendLine("    @CreationUserName,")
                    .AppendLine("    @AccountId,")
                    .AppendLine("    @AccountName")
                    .AppendLine(");");

                await using var command = new SqlCommand(query.ToString(), cn, transaction);

                SetListCommand(phone, command);

                var result = await command.ExecuteNonQueryAsync();


                if (result != 1)
                {
                    await transaction.RollbackAsync();
                    return false;
                }
            }

            await transaction.CommitAsync();
            return true;

        }






/*
        private static void SetListCommand(IList<Phone> phones, SqlCommand command)
        {
            var index = 0;

            foreach (var phone in phones)
            {
               command.Parameters.Add(new SqlParameter($"@Id{index}", phone.Id == Guid.Empty ? Guid.NewGuid() : phone.Id);
               command.Parameters.Add(new SqlParameter($"@DDD{index}", phone.DDD);
               command.Parameters.Add(new SqlParameter($"@Telefone{index}", phone.Number);

               command.Parameters.Add(new SqlParameter($"@Note{index}", (object?)phone.Note ?? DBNull.Value);
               command.Parameters.Add(new SqlParameter($"@IsPrimary{index}", phone.IsPrimary ?? false);
               command.Parameters.Add(new SqlParameter($"@IsWhatsApp{index}", phone.IsWhatsApp ?? false);
               command.Parameters.Add(new SqlParameter($"@RecordStatus{index}", phone.RecordStatus);

               command.Parameters.Add(new SqlParameter($"@CreationDate{index}", DateTime.UtcNow);
               command.Parameters.Add(new SqlParameter($"@CreationUserId{index}", phone.UserId);
               command.Parameters.Add(new SqlParameter($"@CreationUserName{index}", phone.UserName);

               command.Parameters.Add(new SqlParameter($"@AccountId{index}", phone.AccountId);
               command.Parameters.Add(new SqlParameter($"@AccountName{index}", phone.AccountName);

                index++;
            }
        }*/
