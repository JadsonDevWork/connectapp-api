using ConnectApp.Domains.Users;
using ConnectApp.Domains.Users.EnderecoEletronico;
using ConnectApp.Domains.Users.Enderecos;
using ConnectApp.Domains.Users.Telefones;
using Data.Sql;
using Microsoft.Data.SqlClient;
using SqlDataReaderShared;
using System.Data;
using System.Text;

namespace ConnectApp.Repositories.Users
{
    public class UserRepository : IUserRepository
    {
        private readonly IConnectionProvider _connectionProvider;
        private readonly IPhoneRepository _phoneRepository;
        private readonly IEmailRepository _emailRepository;
        private readonly IAddressRepository _addressRepository;

        public UserRepository(IConnectionProvider connectionProvider, IPhoneRepository phoneRepository, IEmailRepository emailRepository, IAddressRepository addressRepository)
        {
            _connectionProvider = connectionProvider;
            _phoneRepository = phoneRepository;
            _emailRepository = emailRepository;
            _addressRepository = addressRepository;
        }

       
        public async Task<User?> GetUserByIdAsync(Guid userId)
        {
            var query = new StringBuilder();
            query.AppendLine("  SELECT  ");


            query.AppendLine(QueryFullJoin().ToString());
            query.AppendLine("  AND U.RecordStatus = 1");
            query.AppendLine("  AND U.Id = @userId");

            query.AppendLine("ORDER BY U.CreationDate DESC, P.CreationDate DESC, E.CreationDate DESC, A.CreationDate DESC;");


            await using var cn = _connectionProvider.GetConnection();
            await cn.OpenAsync();
            using var command = new SqlCommand(query.ToString(), cn);
            command.Parameters.Add(new SqlParameter("@userId", userId));
           
            await using var reader = await command.ExecuteReaderAsync();

            User? user = null;

            while (await reader.ReadAsync())
            {
                user ??= GetDataRecordInner(reader);
                FillCollections(user, reader);
            }
            return user;            
        }
        public async Task<IList<User?>> GetUserByAccountId(Guid accountId)
        {
            var query = new StringBuilder();
            query.AppendLine("  SELECT  ");

            query.AppendLine(QueryFullJoin().ToString());
            query.AppendLine("  AND U.RecordStatus = 1");
            query.AppendLine("  AND U.AccountId = @accountId");

            query.AppendLine("ORDER BY U.CreationDate DESC, P.CreationDate DESC, E.CreationDate DESC, A.CreationDate DESC;");

            using var connection = _connectionProvider.GetConnection();
            await connection.OpenAsync();

            using var command = new SqlCommand(query.ToString(), connection);
            command.Parameters.Add(new SqlParameter("@accountId", accountId));

            await using var reader = await command.ExecuteReaderAsync();

            var users = new List<User>();

            while (await reader.ReadAsync())
            {
                var userId = reader.GetGuidValue("UserId");

                var user = users.FirstOrDefault(u => u.Id == userId);
                if (user == null)
                {
                    user = GetDataRecordInner(reader);
                    users.Add(user);
                }

                FillCollections(user, reader);
            }
            return users;
        }
        public async Task<User?> GetUserByIdCredentials(Guid idUser)
        {
            var commandText = new StringBuilder()
            .AppendLine("SELECT")
            .AppendLine("    [Id]")
            .AppendLine("   ,[Code]")
            .AppendLine("   ,[Name]")
            .AppendLine("   ,[CPF]")
            .AppendLine("   ,[AccessKey]")
            .AppendLine("   ,[Password]")
            .AppendLine("   ,[TypeCode]")
            .AppendLine("   ,[TypeName]")
            .AppendLine("   ,[ProfileCode]")
            .AppendLine("   ,[ProfileName]")
            .AppendLine("   ,[StatusCode]")
            .AppendLine("   ,[StatusName]")
            .AppendLine("   ,[LastAccess]")
            .AppendLine("   ,[AccessCount]")
            .AppendLine("   ,[Avatar]")
            .AppendLine("   ,[Note]")
            .AppendLine("   ,[AccountId]")
            .AppendLine("   ,[AccountName]")
            .AppendLine("   ,[CreationDate]")
            .AppendLine("   ,[CreationUserId]")
            .AppendLine("   ,[CreationUserName]")
            .AppendLine("   ,[ChangeDate]")
            .AppendLine("   ,[ChangeUserId]")
            .AppendLine("   ,[ChangeUserName]")
            .AppendLine("   ,[ExclusionDate]")
            .AppendLine("   ,[ExclusionUserId]")
            .AppendLine("   ,[ExclusionUserName]")
            .AppendLine("   ,[RecordStatus]")

            .AppendLine("FROM [JAYTECHAPPDB].[DBO].[User] ")

            .AppendLine("WHERE [Id] = @idUser ")
            .AppendLine("AND [RecordStatus] = 1  ");

            await using var cn = _connectionProvider.GetConnection();
            await cn.OpenAsync();
            await using var cm = cn.CreateCommand();
            cm.CommandText = commandText.ToString();
            cm.Parameters.Add(new SqlParameter($"@idUser", idUser));

            await using var reader = await cm.ExecuteReaderAsync();

            User? user = null;

            while (await reader.ReadAsync())
            {
                user ??= GetDataRecord(reader);
            }

            return user;            

        }
        public async Task<IList<User>> GetAllUserAsync()
        {
            var users = new List<User>();
            var commandText = new StringBuilder()
                .AppendLine("SELECT")
                .AppendLine("    [Id]")
                .AppendLine("    ,[Code]")
                .AppendLine("    ,[Name]")
                .AppendLine("    ,[CPF]")
                .AppendLine("    ,[AccessKey]")
                .AppendLine("    ,[Password]")
                .AppendLine("    ,[TypeCode]")
                .AppendLine("    ,[TypeName]")
                .AppendLine("    ,[ProfileCode]")
                .AppendLine("    ,[ProfileName]")
                .AppendLine("    ,[StatusCode]")
                .AppendLine("    ,[StatusName]")
                .AppendLine("    ,[LastAccess]")
                .AppendLine("    ,[AccessCount]")
                .AppendLine("    ,[Avatar]")
                .AppendLine("    ,[Note]")
                .AppendLine("    ,[AccountId]")
                .AppendLine("    ,[AccountName]")
                .AppendLine("    ,[CreationDate]")
                .AppendLine("    ,[CreationUserId]")
                .AppendLine("    ,[CreationUserName]")
                .AppendLine("    ,[ChangeDate]")
                .AppendLine("    ,[ChangeUserId]")
                .AppendLine("    ,[ChangeUserName]")
                .AppendLine("    ,[ExclusionDate]")
                .AppendLine("    ,[ExclusionUserId]")
                .AppendLine("    ,[ExclusionUserName]")
                .AppendLine("    ,[RecordStatus]")
                .AppendLine("FROM [JAYTECHAPPDB].[DBO].[USER]")
                .AppendLine("WHERE [RecordStatus] = 1");

            await using var cn = _connectionProvider.GetConnection();
            await cn.OpenAsync();
            await using var cm = cn.CreateCommand();
            cm.CommandText = commandText.ToString();

            await using var reader = await cm.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                users.Add(GetDataRecordInner(reader));
            }

            return users;
        }
        public async Task<bool?> GetUserByAccessKeyAsync(string accessKey)
        {
            var commandText = new StringBuilder()
                .AppendLine("SELECT")
                .AppendLine("    [Id]")
                .AppendLine("    ,[Code]")
                .AppendLine("    ,[Name]")
                .AppendLine("    ,[CPF]")
                .AppendLine("    ,[AccessKey]")
                .AppendLine("    ,[Password]")
                .AppendLine("    ,[TypeCode]")
                .AppendLine("    ,[TypeName]")
                .AppendLine("    ,[ProfileCode]")
                .AppendLine("    ,[ProfileName]")
                .AppendLine("    ,[StatusCode]")
                .AppendLine("    ,[StatusName]")
                .AppendLine("    ,[LastAccess]")
                .AppendLine("    ,[AccessCount]")
                .AppendLine("    ,[Avatar]")
                .AppendLine("    ,[Note]")
                .AppendLine("    ,[AccountId]")
                .AppendLine("    ,[AccountName]")
                .AppendLine("    ,[CreationDate]")
                .AppendLine("    ,[CreationUserId]")
                .AppendLine("    ,[CreationUserName]")
                .AppendLine("    ,[ChangeDate]")
                .AppendLine("    ,[ChangeUserId]")
                .AppendLine("    ,[ChangeUserName]")
                .AppendLine("    ,[ExclusionDate]")
                .AppendLine("    ,[ExclusionUserId]")
                .AppendLine("    ,[ExclusionUserName]")
                .AppendLine("    ,[RecordStatus]")

                .AppendLine("FROM [JAYTECHAPPDB].[DBO].[USER]")

                .AppendLine("WHERE 1 = 1 ")
                .AppendLine("AND [AccessKey] COLLATE SQL_Latin1_General_CP1_CS_AS = @AccessKey")
                .AppendLine("AND [RecordStatus] = 1");


            await using var cn = _connectionProvider.GetConnection();
            await cn.OpenAsync();
            await using var cm = cn.CreateCommand();
            cm.CommandText = commandText.ToString();
            cm.Parameters.Add(new SqlParameter($"@AccessKey", accessKey));

            await using var reader = await cm.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                GetDataRecordInner(reader);
                return true;
            }
            return false;
        }
        public async Task InsertByUserAsync(User user)
        {
            var commandText = new StringBuilder()
              .AppendLine("INSERT INTO [JAYTECHAPPDB].[DBO].[USER]")
              .AppendLine("(")
              .AppendLine("    [Id],")
              .AppendLine("    [Name],")
              .AppendLine("    [CPF],")
              .AppendLine("    [AccessKey],")
              .AppendLine("    [Password],")
              .AppendLine("    [TypeCode],")
              .AppendLine("    [TypeName],")
              .AppendLine("    [ProfileCode],")
              .AppendLine("    [ProfileName],")
              .AppendLine("    [StatusCode],")
              .AppendLine("    [StatusName],")
              .AppendLine("    [LastAccess],")
              .AppendLine("    [AccessCount],")
              .AppendLine("    [Avatar],")
              .AppendLine("    [Note],")
              .AppendLine("    [AccountId],")
              .AppendLine("    [AccountName],")
              .AppendLine("    [CreationDate],")
              .AppendLine("    [CreationUserId],")
              .AppendLine("    [CreationUserName],")

              .AppendLine("    [RecordStatus]")

              .AppendLine(") VALUES (")

              .AppendLine("    @Id,")
              .AppendLine("    @Name,")
              .AppendLine("    @CPF,")
              .AppendLine("    @AccessKey,")
              .AppendLine("    @Password,")
              .AppendLine("    @TypeCode,")
              .AppendLine("    @TypeName,")
              .AppendLine("    @ProfileCode,")
              .AppendLine("    @ProfileName,")
              .AppendLine("    @StatusCode,")
              .AppendLine("    @StatusName,")
              .AppendLine("    @LastAccess,")
              .AppendLine("    @AccessCount,")
              .AppendLine("    @Avatar,")
              .AppendLine("    @Note,")
              .AppendLine("    @AccountId,")
              .AppendLine("    @AccountName,")
              .AppendLine("    @CreationDate,")
              .AppendLine("    @CreationUserId,")
              .AppendLine("    @CreationUserName,")
              .AppendLine("    @RecordStatus")
              .AppendLine(")");

            await using var connection = _connectionProvider.GetConnection();
            await connection.OpenAsync();
            await using var transaction = connection.BeginTransaction();

            await using var cmd = connection.CreateCommand();
            cmd.Transaction = transaction;
            cmd.CommandText = commandText.ToString();

            AddUserParameters(cmd, user);

            var rowsAffected = await cmd.ExecuteNonQueryAsync();


            if (rowsAffected != 1)
            {
                await transaction.RollbackAsync();
                throw new Exception("Falha ao inserir usuário");
            }

            try
            {
                if (user.Phones.Any())
                    await _phoneRepository.CreateAsync(user.Phones, connection, transaction);

                if (user.Emails.Any())
                    await _emailRepository.InsertListAsync(user.Id, user.Emails, connection, transaction);

                if (user.Addresses.Any())
                    await _addressRepository.InsertListAsync(user.Id, user.Addresses, connection, transaction);

                await transaction.CommitAsync();
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        public async Task<bool> InsertAsync(User user)
        {
            var commandText = new StringBuilder()
              .AppendLine("INSERT INTO [JAYTECHAPPDB].[DBO].[USER]")
              .AppendLine("(")
              .AppendLine("    [Id],")

              .AppendLine("    [Name],")
              .AppendLine("    [CPF],")
              .AppendLine("    [AccessKey],")
              .AppendLine("    [Password],")
              .AppendLine("    [TypeCode],")
              .AppendLine("    [TypeName],")
              .AppendLine("    [ProfileCode],")
              .AppendLine("    [ProfileName],")
              .AppendLine("    [StatusCode],")
              .AppendLine("    [StatusName],")
              .AppendLine("    [LastAccess],")
              .AppendLine("    [AccessCount],")
              .AppendLine("    [Avatar],")
              .AppendLine("    [Note],")

              .AppendLine("    [AccountId],")
              .AppendLine("    [AccountName],")
              .AppendLine("    [CreationDate],")
              .AppendLine("    [CreationUserId],")
              .AppendLine("    [CreationUserName],")
              .AppendLine("    [RecordStatus]")

              .AppendLine(") VALUES (")
              .AppendLine("    @Id,")

              .AppendLine("    @Name,")
              .AppendLine("    @CPF,")
              .AppendLine("    @AccessKey,")
              .AppendLine("    @Password,")
              .AppendLine("    @TypeCode,")
              .AppendLine("    @TypeName,")
              .AppendLine("    @ProfileCode,")
              .AppendLine("    @ProfileName,")
              .AppendLine("    @StatusCode,")
              .AppendLine("    @StatusName,")
              .AppendLine("    @LastAccess,")
              .AppendLine("    @AccessCount,")
              .AppendLine("    @Avatar,")
              .AppendLine("    @Note,")

              .AppendLine("    @AccountId,")
              .AppendLine("    @AccountName,")
              .AppendLine("    @CreationDate,")
              .AppendLine("    @CreationUserId,")
              .AppendLine("    @CreationUserName,")
              .AppendLine("    @RecordStatus")

              .AppendLine(")");

            await using var cn = _connectionProvider.GetConnection();
            await cn.OpenAsync();

            await using var cm = cn.CreateCommand();
            cm.CommandText = commandText.ToString();

            AddUserParameters(cm, user);

            var result = await cm.ExecuteScalarAsync();
            if (result != null)
            {
                return true;
            }
            return false;
        }
        public async Task<User?> UpdateUserAsync(User user)
        {
            var commandText = new StringBuilder()
                .AppendLine("UPDATE [JAYTECHAPPDB].[DBO].[USER]")
                .AppendLine("SET")
                .AppendLine("    [Name] = @Name,")
                .AppendLine("    [CPF] = @CPF,")
                .AppendLine("    [AccessKey] = @AccessKey,")
                .AppendLine("    [Password] = @Password,")
                .AppendLine("    [TypeCode] = @TypeCode,")
                .AppendLine("    [TypeName] = @TypeName,")
                .AppendLine("    [ProfileCode] = @ProfileCode,")
                .AppendLine("    [ProfileName] = @ProfileName,")
                .AppendLine("    [StatusCode] = @StatusCode,")
                .AppendLine("    [StatusName] = @StatusName,")
                .AppendLine("    [LastAccess] = @LastAccess,")
                .AppendLine("    [AccessCount] = @AccessCount,")
                .AppendLine("    [Avatar] = @Avatar,")
                .AppendLine("    [Note] = @Note,")
                .AppendLine("    [ChangeDate] = @ChangeDate,")
                .AppendLine("    [ChangeUserId] = @ChangeUserId,")
                .AppendLine("    [ChangeUserName] = @ChangeUserName,")
                .AppendLine("    [RecordStatus] = @RecordStatus")

                .AppendLine("WHERE [Id] = @Id");


            await using var connection = _connectionProvider.GetConnection();
            await connection.OpenAsync();
            await using var transaction = connection.BeginTransaction();

            await using var cmd = connection.CreateCommand();
            cmd.Transaction = transaction;
            cmd.CommandText = commandText.ToString();

            AddUserParameters(cmd, user);

            try
            {
                if (user.Phones.Any())
                    await _phoneRepository.UpdateListAsync(user.Phones, connection, transaction);

                if (user.Emails.Any())
                    await _emailRepository.UpdateListAsync(user.Emails, connection, transaction);

                if (user.Addresses.Any())
                    await _addressRepository.UpdateListAsync(user.Addresses, connection, transaction);

                await transaction.CommitAsync();
                return user;
            }

            catch
            (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
            
        }
        public async Task<bool> UpdateLastAcess(User user)
        {
            var commandText = new StringBuilder()

                .AppendLine("UPDATE [JAYTECHAPPDB].[DBO].[USER]")
                .AppendLine("SET")
                .AppendLine("    [LastAccess] = @LastAccess,")
                .AppendLine("    [AccessCount] = @AccessCount")
                .AppendLine("WHERE [Id] = @Id");

            await using var cn = _connectionProvider.GetConnection();
            await cn.OpenAsync();

            await using var cm = cn.CreateCommand();
            cm.CommandText = commandText.ToString();

            cm.Parameters.Add(new SqlParameter($"@Id", user.Id));
            cm.Parameters.Add(new SqlParameter($"@LastAccess", user.LastAccess ));
            cm.Parameters.Add(new SqlParameter($"@AccessCount", user.AccessCount ));

            var rowsAffected = await cm.ExecuteNonQueryAsync();
            if (rowsAffected > 0) {
                return true;
            }

            return false;
        }
      
        //=======================Metodos===========================//
        
        private static void AddUserParameters(SqlCommand cm, User user)
        {
           
            cm.Parameters.Add(new SqlParameter($"@Id", user.Id));

            cm.Parameters.Add(new SqlParameter($"@Name", user.Name ?? (object)DBNull.Value));
            cm.Parameters.Add(new SqlParameter($"@CPF", user.CPF ?? (object)DBNull.Value));
            cm.Parameters.Add(new SqlParameter($"@AccessKey", user.AccessKey ?? (object)DBNull.Value));
            cm.Parameters.Add(new SqlParameter($"@Password", user.Password ?? (object)DBNull.Value));

            cm.Parameters.Add(new SqlParameter($"@TypeCode", user.TypeCode ?? (object)DBNull.Value));
            cm.Parameters.Add(new SqlParameter($"@TypeName", user.TypeName ?? (object)DBNull.Value));
            cm.Parameters.Add(new SqlParameter($"@ProfileCode", user.ProfileCode ?? (object)DBNull.Value));
            cm.Parameters.Add(new SqlParameter($"@ProfileName", user.ProfileName ?? (object)DBNull.Value));
            cm.Parameters.Add(new SqlParameter($"@StatusCode", user.StatusCode ?? (object)DBNull.Value));
            cm.Parameters.Add(new SqlParameter($"@StatusName", user.StatusName ?? (object)DBNull.Value));

            cm.Parameters.Add(new SqlParameter($"@LastAccess", user.LastAccess ?? (object)DBNull.Value));
            cm.Parameters.Add(new SqlParameter($"@AccessCount", user.AccessCount ?? (object)DBNull.Value));
            cm.Parameters.Add(new SqlParameter($"@Avatar", user.Avatar ?? (object)DBNull.Value));
            cm.Parameters.Add(new SqlParameter($"@Note", user.Note ?? (object)DBNull.Value));

           
            cm.Parameters.Add(new SqlParameter($"@AccountId", user.AccountId));
            cm.Parameters.Add(new SqlParameter($"@AccountName", user.AccountName ?? (object)DBNull.Value));

            cm.Parameters.Add(new SqlParameter($"@CreationDate", user.CreationDate));
            cm.Parameters.Add(new SqlParameter($"@CreationUserId", user.CreationUserId));
            cm.Parameters.Add(new SqlParameter($"@CreationUserName", user.CreationUserName ?? (object)DBNull.Value));

           
            cm.Parameters.Add(new SqlParameter($"@ChangeDate", user.ChangeDate ?? (object)DBNull.Value));
            cm.Parameters.Add(new SqlParameter($"@ChangeUserId", user.ChangeUserId ?? (object)DBNull.Value));
            cm.Parameters.Add(new SqlParameter($"@ChangeUserName", user.ChangeUserName ?? (object)DBNull.Value));
            cm.Parameters.Add(new SqlParameter($"@ExclusionDate", user.ExclusionDate ?? (object)DBNull.Value));
            cm.Parameters.Add(new SqlParameter($"@ExclusionUserId", user.ExclusionUserId ?? (object)DBNull.Value));
            cm.Parameters.Add(new SqlParameter($"@ExclusionUserName", user.ExclusionUserName ?? (object)DBNull.Value));

            cm.Parameters.Add(new SqlParameter($"@RecordStatus", user.RecordStatus));
        }
        private static void AddUserUpdateParameters(SqlCommand cm, User user)
        {
            cm.Parameters.Add(new SqlParameter($"@Id", user.Id));

            cm.Parameters.Add(new SqlParameter($"@Name", user.Name ?? (object)DBNull.Value));
            cm.Parameters.Add(new SqlParameter($"@CPF", user.CPF ?? (object)DBNull.Value));
            cm.Parameters.Add(new SqlParameter($"@AccessKey", user.AccessKey ?? (object)DBNull.Value));
            cm.Parameters.Add(new SqlParameter($"@Password", user.Password ?? (object)DBNull.Value));


            cm.Parameters.Add(new SqlParameter($"@TypeCode", user.TypeCode ?? (object)DBNull.Value));
            cm.Parameters.Add(new SqlParameter($"@TypeName", user.TypeName ?? (object)DBNull.Value));
            cm.Parameters.Add(new SqlParameter($"@ProfileCode", user.ProfileCode ?? (object)DBNull.Value));
            cm.Parameters.Add(new SqlParameter($"@ProfileName", user.ProfileName ?? (object)DBNull.Value));
            cm.Parameters.Add(new SqlParameter($"@StatusCode", user.StatusCode ?? (object)DBNull.Value));
            cm.Parameters.Add(new SqlParameter($"@StatusName", user.StatusName ?? (object)DBNull.Value));

            cm.Parameters.Add(new SqlParameter($"@LastAccess", user.LastAccess ?? (object)DBNull.Value));
            cm.Parameters.Add(new SqlParameter($"@AccessCount", user.AccessCount ?? (object)DBNull.Value));
            cm.Parameters.Add(new SqlParameter($"@Avatar", user.Avatar ?? (object)DBNull.Value));
            cm.Parameters.Add(new SqlParameter($"@Note", user.Note ?? (object)DBNull.Value));

            // Auditoria de Alteração
            cm.Parameters.Add(new SqlParameter($"@ChangeDate", DateTime.UtcNow));
            cm.Parameters.Add(new SqlParameter($"@ChangeUserId", user.ChangeUserId ?? (object)DBNull.Value));
            cm.Parameters.Add(new SqlParameter($"@ChangeUserName", user.ChangeUserName ?? (object)DBNull.Value));

            cm.Parameters.Add(new SqlParameter($"@RecordStatus", user.RecordStatus));
        }
        private static User GetDataRecordInner(SqlDataReader reader)
        {
            var result = new User
            {
               
                Id = reader.GetGuidValue("UserId"),
                Code = reader.GetIntValue("UserCode"),
                Name = reader.GetString("UserName"),
                CPF = reader.GetNullableString("CPF"),
                AccessKey = reader.GetString("AccessKey"),
              
                TypeCode = reader.GetNullableInt("TypeCode"),
                TypeName = reader.GetNullableString("TypeName"),
                ProfileCode = reader.GetNullableInt("ProfileCode"),
                ProfileName = reader.GetNullableString("ProfileName"),
                StatusCode = reader.GetNullableInt("StatusCode"),
                StatusName = reader.GetNullableString("StatusName"),
                
                LastAccess = reader.GetNullableDateTime("LastAccess"),
                AccessCount = reader.GetNullableInt("AccessCount"),
                Avatar = reader.GetNullableString("Avatar"),
                Note = reader.GetNullableString("UserNote"),
                
                AccountId = reader.GetGuidValue("AccountId"),
                AccountName = reader.GetString("AccountName"),
                
                CreationDate = reader.GetDateTime("UserCreationDate"),
                CreationUserId = reader.GetGuidValue("UserCreationUserId"),
                CreationUserName = reader.GetStringValue("UserCreationUserName"),
                
                ChangeDate = null,
                ChangeUserId = null,
                ChangeUserName = null,

                ExclusionDate = null,
                ExclusionUserId = null,
                ExclusionUserName = null,

                RecordStatus = reader.GetBoolean("UserRecordStatus")
            };

            return result;
        }
        private static User GetDataRecord(SqlDataReader reader)
        {
            var result = new User
            {
                Id = reader.GetGuidValue("Id"),
                Code = reader.GetIntValue("Code"),
                Name = reader.GetString("Name"),
                CPF = reader.GetNullableString("CPF"),
                AccessKey = reader.GetString("AccessKey"),
               
                TypeCode = reader.GetNullableInt("TypeCode"),
                TypeName = reader.GetNullableString("TypeName"),
                ProfileCode = reader.GetNullableInt("ProfileCode"),
                ProfileName = reader.GetNullableString("ProfileName"),
                StatusCode = reader.GetNullableInt("StatusCode"),
                StatusName = reader.GetNullableString("StatusName"),

                LastAccess = reader.GetNullableDateTime("LastAccess"),
                AccessCount = reader.GetNullableInt("AccessCount"),
                Avatar = reader.GetNullableString("Avatar"),
                Note = reader.GetNullableString("Note"),

                AccountId = reader.GetGuidValue("AccountId"),
                AccountName = reader.GetString("AccountName"),

                CreationDate = reader.GetDateTime("CreationDate"),
                CreationUserId = reader.GetGuidValue("CreationUserId"),
                CreationUserName = reader.GetString("CreationUserName"),

                ChangeDate = reader.GetNullableDateTime("ChangeDate"),
                ChangeUserId = reader.GetNullableGuid("ChangeUserId"),
                ChangeUserName = reader.GetNullableString("ChangeUserName"),

                ExclusionDate = reader.GetNullableDateTime("ExclusionDate"),
                ExclusionUserId = reader.GetNullableGuid("ExclusionUserId"),
                ExclusionUserName = reader.GetNullableString("ExclusionUserName"),

                RecordStatus = reader.GetBoolean("RecordStatus")
            };

            return result;
        }
        private static StringBuilder QueryFullJoin()
        {
            var query = new StringBuilder();

            query.AppendLine("    U.Id AS UserId,");
            query.AppendLine("    U.Code AS UserCode,");
            query.AppendLine("    U.Name AS UserName,");
            query.AppendLine("    U.CPF,");
            query.AppendLine("    U.AccessKey,");
            query.AppendLine("    U.TypeCode,");
            query.AppendLine("    U.TypeName,");
            query.AppendLine("    U.ProfileCode,");
            query.AppendLine("    U.ProfileName,");
            query.AppendLine("    U.StatusCode,");
            query.AppendLine("    U.StatusName,");
            query.AppendLine("    U.LastAccess,");
            query.AppendLine("    U.AccessCount,");
            query.AppendLine("    U.Avatar,");
            query.AppendLine("    U.Note AS UserNote,");
            query.AppendLine("    U.RecordStatus AS UserRecordStatus,");
            query.AppendLine("    U.AccountId,");
            query.AppendLine("    U.AccountName,");
            query.AppendLine("    U.CreationDate AS UserCreationDate,");
            query.AppendLine("    U.CreationUserId AS UserCreationUserId,");
            query.AppendLine("    U.CreationUserName AS UserCreationUserName,");
            query.AppendLine("    U.RecordStatus as UserRecordStatus,");
            // ===== PHONE =====;
            query.AppendLine("    P.Id AS PhoneId,");
            query.AppendLine("    P.Code AS PhoneCode,");
            query.AppendLine("    P.DDD,");
            query.AppendLine("    P.Telefone,");
            query.AppendLine("    P.Note AS PhoneNote,");
            query.AppendLine("    P.IsPrimary AS PhoneIsPrimary,");
            query.AppendLine("    P.IsWhatsApp,");
            query.AppendLine("    P.CreationDate AS PhoneCreationDate,");
            query.AppendLine("    P.RecordStatus as PhoneRecordStatus,");
            query.AppendLine("    P.AccountId as PhoneAccountId,");
            query.AppendLine("    P.AccountName as PhoneAccountName,");
            // ===== EMAIL =====;
            query.AppendLine("    E.Id AS EmailId,");
            query.AppendLine("    E.Code AS EmailCode,");
            query.AppendLine("    E.Endereco_Eletronico,");
            query.AppendLine("    E.Note AS EmailNote,");
            query.AppendLine("    E.IsPrimary AS EmailIsPrimary,");
            query.AppendLine("    E.CreationDate AS EmailCreationDate,");
            query.AppendLine("    E.RecordStatus as EmailRecodorStatus,");
            query.AppendLine("    E.AccountId as EmailAccountId,");
            query.AppendLine("    E.AccountName as EmailAccountName,");
            // ===== ADDRESS =====;
            query.AppendLine("    A.Id AS AddressId,");
            query.AppendLine("    A.Code AS AddressCode,");
            query.AppendLine("    A.EnderecoCompleto,");
            query.AppendLine("    A.Type AS AddressType,");
            query.AppendLine("    A.Street,");
            query.AppendLine("    A.Number,");
            query.AppendLine("    A.Complement,");
            query.AppendLine("    A.District,");
            query.AppendLine("    A.City,");
            query.AppendLine("    A.State,");
            query.AppendLine("    A.Country,");
            query.AppendLine("    A.ZipCode,");
            query.AppendLine("    A.IsPrimary AS AddressIsPrimary,");
            query.AppendLine("    A.CreationDate AS AddressCreationDate,");
            query.AppendLine("    A.RecordStatus as AddressRecordStatus,");
            query.AppendLine("    A.AccountId as AddressAccountId,");
            query.AppendLine("    A.AccountName as AddressAccountName");
            // FROM e JOINS;
            query.AppendLine(" FROM [JaytechAppDB].[dbo].[User] U");
            query.AppendLine("LEFT JOIN [JaytechAppDB].[dbo].[Phone] P    ON P.CreationUserId = U.Id   AND P.RecordStatus = 1");
            query.AppendLine("LEFT JOIN [JaytechAppDB].[dbo].[Email] E    ON E.CreationUserId = U.Id   AND E.RecordStatus = 1");
            query.AppendLine("LEFT JOIN [JaytechAppDB].[dbo].[Address] A    ON A.CreationUserId = U.Id   AND A.RecordStatus = 1");
            // WHERE;
            query.AppendLine("WHERE 1 = 1");

            return query;

        }
        private static void FillCollections(User user, SqlDataReader reader)
        {
            
            var emailId = reader.GetNullableGuid("EmailId");
            if (emailId.HasValue && !user.Emails.Any(e => e.Id == emailId.Value))
            {
                user.Emails.Add(new Email
                {
                    Id = emailId.Value,
                    EmailAddress = reader.GetString("Endereco_Eletronico"),
                    IsPrimary = reader.GetBoolean("EmailIsPrimary"),
                    RecordStatus = reader.GetBoolean("EmailRecodorStatus"),
                    AccountId = reader.GetGuid("EmailAccountId"),
                    AccountName = reader.GetString("EmailAccountName"),
                    Note = reader.GetString("EmailNote")

                });
            }
     

            var phoneId = reader.GetNullableGuid("PhoneId");
            if (phoneId.HasValue)
            {
                user.Phones ??= [];

                if (!user.Phones.Any(p => p.Id == phoneId.Value))
                {
                    
                    string dddRaw = reader.IsDBNull(reader.GetOrdinal("DDD")) ? "0": reader.GetString("DDD");

                    string numberRaw = reader.IsDBNull(reader.GetOrdinal("Telefone")) ? "0" : reader.GetString("Telefone");

                    user.Phones.Add(new Phone
                    {
                        Id = phoneId.Value,
                        DDD = int.TryParse(dddRaw, out var ddd) ? ddd : 0,
                        Number = long.TryParse(numberRaw, out var number) ? number : 0,
                        IsPrimary = reader.GetBoolean("PhoneIsPrimary"),
                        IsWhatsApp = reader.GetBoolean("IsWhatsApp"),
                        RecordStatus = reader.GetBoolean("PhoneRecordStatus"),

                        AccountId = reader.GetGuidValue("PhoneAccountId"),
                        AccountName = reader.GetString("PhoneAccountName")
                        //CreationDate = reader.GetDateTime("PhoneCreationDate"),
                        //CreationUserId = reader.GetGuidValue("UserCreationUserId")
                    });
                }
            }

            var addressId = reader.GetNullableGuid("AddressId");
            if (addressId.HasValue && !user.Addresses.Any(a => a.Id == addressId.Value))
            {
                user.Addresses.Add(new Address
                {
                    Id = addressId.Value,
                    Type = reader.GetNullableString("AddressType"),
                    EnderecoCompleto = reader.GetString("EnderecoCompleto"),
                    Street = reader.GetString("Street"),
                    Number = reader.GetNullableString("Number"),
                    Complement = reader.GetNullableString("Complement"),
                    District = reader.GetString("District"),
                    City = reader.GetString("City"),
                    State = reader.GetString("State"),
                    Country = reader.GetString("Country"),
                    ZipCode = reader.GetString("ZipCode"),
                    IsPrimary = reader.GetBoolean("AddressIsPrimary"),
                    RecordStatus = reader.GetBoolean("AddressRecordStatus"),
                    AccountId = reader.GetGuid("AddressAccountId"),
                    AccountName = reader.GetString("AddressAccountName")                    
                });
            }
        }
    }
}