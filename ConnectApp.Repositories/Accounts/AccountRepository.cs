using ConnectApp.Domains.Accounts;
using Data.Sql;
using SqlDataReaderShared;
using Microsoft.Data.SqlClient;
using System.Text;
using System.Data;

namespace ConnectApp.Repositories.Accounts
{
    public class AccountRepository : IAccountRepository
    {
        public readonly IConnectionProvider _connectionProvider;
        public AccountRepository(IConnectionProvider connectionProvider)
        {
            _connectionProvider = connectionProvider;
        }

        //---------------------GET BY ID---------------------//
        public async Task<Account?> GetByIdAsync(Guid id)
        {
            await using var cn = _connectionProvider.GetConnection();
            await cn.OpenAsync();

            var query = new StringBuilder()
                .AppendLine("SELECT ")
                .AppendLine("   [Id]")
                .AppendLine("  ,[Name]")
                .AppendLine("  ,[CNPJ]")
                .AppendLine("  ,[Ativa]")
                .AppendLine("  ,[TemaPadrao]")
                .AppendLine("  ,[UrlLogo]")
                .AppendLine("  ,[UrlIcone]")
                .AppendLine("  ,[UrlImagemLogin]")
                .AppendLine("  ,[UrlImagemDashboard]")
                .AppendLine("  ,[CreationDate]")
                .AppendLine("  ,[CreationUserId]")
                .AppendLine("  ,[CreationUserName]")
                .AppendLine("  ,[ChangeDate]")
                .AppendLine("  ,[ChangeUserId]")
                .AppendLine("  ,[ChangeUserName]")
                .AppendLine("  ,[ExclusionDate]")
                .AppendLine("  ,[ExclusionUserId]")
                .AppendLine("  ,[ExclusionUserName]")
                .AppendLine("  ,[RecordStatus]")
                .AppendLine("   FROM [JAYTECHAPPDB].[DBO].[Account]")
                .AppendLine("   WHERE [Id] = @Id")
                .AppendLine("   AND [RecordStatus] = 1");

            using var command = new SqlCommand(query.ToString(), cn);
            command.Parameters.Clear();
            command.Parameters.AddWithValue("@Id", id);

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return ReaderAccount(reader);
            }
            return null;
        }

        public async Task<List<Account>> GetAllAsync()
        {
            var accounts = new List<Account>();
            await using var cn = _connectionProvider.GetConnection();
            await cn.OpenAsync();

            var query = new StringBuilder()
                .AppendLine("SELECT ")
                .AppendLine("   [Id]")
                .AppendLine("  ,[Name]")
                .AppendLine("  ,[CNPJ]")
                .AppendLine("  ,[Ativa]")
                .AppendLine("  ,[TemaPadrao]")
                .AppendLine("  ,[UrlLogo]")
                .AppendLine("  ,[UrlIcone]")
                .AppendLine("  ,[UrlImagemLogin]")
                .AppendLine("  ,[UrlImagemDashboard]")
                .AppendLine("  ,[CreationDate]")
                .AppendLine("  ,[CreationUserId]")
                .AppendLine("  ,[CreationUserName]")
                .AppendLine("  ,[ChangeDate]")
                .AppendLine("  ,[ChangeUserId]")
                .AppendLine("  ,[ChangeUserName]")
                .AppendLine("  ,[ExclusionDate]")
                .AppendLine("  ,[ExclusionUserId]")
                .AppendLine("  ,[ExclusionUserName]")
                .AppendLine("  ,[RecordStatus]")
                .AppendLine("FROM [JAYTECHAPPDB].[DBO].[Account]")
                .AppendLine("WHERE [RecordStatus] = 1");

            using var command = new SqlCommand(query.ToString(), cn);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                accounts.Add(ReaderAccount(reader));
            }
            return accounts;
        }

        //---------------------CREATE---------------------//
        public async Task<Account> CreateAsync(Account account)
        {
            var query = new StringBuilder()
                .AppendLine("INSERT INTO [JAYTECHAPPDB].[DBO].[Account] (")
                .AppendLine("    [Id]")
                .AppendLine("  , [Name]")
                .AppendLine("  , [CNPJ]")
                .AppendLine("  , [Ativa]")
                .AppendLine("  , [TemaPadrao]")
                .AppendLine("  , [UrlLogo]")
                .AppendLine("  , [UrlIcone]")
                .AppendLine("  , [UrlImagemLogin]")
                .AppendLine("  , [UrlImagemDashboard]")
                .AppendLine("  , [CreationDate]")
                .AppendLine("  , [CreationUserId]")
                .AppendLine("  , [CreationUserName]")
                .AppendLine("  , [ChangeDate]")
                .AppendLine("  , [ChangeUserId]")
                .AppendLine("  , [ChangeUserName]")
                .AppendLine("  , [ExclusionDate]")
                .AppendLine("  , [ExclusionUserId]")
                .AppendLine("  , [ExclusionUserName]")
                .AppendLine("  , [RecordStatus]")
                .AppendLine(" )  ")
                .AppendLine("    OUTPUT INSERTED.Id")
                .AppendLine("    VALUES (")
                .AppendLine("    @Id")
                .AppendLine("  , @Name")
                .AppendLine("  , @CNPJ")
                .AppendLine("  , @Ativa")
                .AppendLine("  , @TemaPadrao")
                .AppendLine("  , @UrlLogo")
                .AppendLine("  , @UrlIcone")
                .AppendLine("  , @UrlImagemLogin")
                .AppendLine("  , @UrlImagemDashboard")
                .AppendLine("  , @CreationDate")
                .AppendLine("  , @CreationUserId")
                .AppendLine("  , @CreationUserName")
                .AppendLine("  , @ChangeDate")
                .AppendLine("  , @ChangeUserId")
                .AppendLine("  , @ChangeUserName")
                .AppendLine("  , @ExclusionDate")
                .AppendLine("  , @ExclusionUserId")
                .AppendLine("  , @ExclusionUserName")
                .AppendLine("  , @RecordStatus")
                .AppendLine(")");

            await using var cn = _connectionProvider.GetConnection();
            await cn.OpenAsync();

            await using var command = new SqlCommand(query.ToString(), cn);
            SetCommand(account, command);

            var result = await command.ExecuteScalarAsync();

            if (result is null || result == DBNull.Value)
            {
                return account;
            }

            var insertedId = (Guid)result;
            account.Id = insertedId;

            return account;
        }

        //---------------------UPDATE---------------------//
        public async Task<bool> UpdateAsync(Account account, Guid id)
        {
            var query = new StringBuilder()
                .AppendLine(" UPDATE [JAYTECHAPPDB].[DBO].[Account] SET")
                .AppendLine("    [Name] = @Name")
                .AppendLine("  , [CNPJ] = @CNPJ")
                .AppendLine("  , [Ativa] = @Ativa")
                .AppendLine("  , [TemaPadrao] = @TemaPadrao")
                .AppendLine("  , [UrlLogo] = @UrlLogo")
                .AppendLine("  , [UrlIcone] = @UrlIcone")
                .AppendLine("  , [UrlImagemLogin] = @UrlImagemLogin")
                .AppendLine("  , [UrlImagemDashboard] = @UrlImagemDashboard")
                .AppendLine("  , [CreationDate] = @CreationDate")
                .AppendLine("  , [CreationUserId] = @CreationUserId")
                .AppendLine("  , [CreationUserName] = @CreationUserName")
                .AppendLine("  , [ChangeDate] = @ChangeDate")
                .AppendLine("  , [ChangeUserId] = @ChangeUserId")
                .AppendLine("  , [ChangeUserName] = @ChangeUserName")
                .AppendLine("  , [ExclusionDate] = @ExclusionDate")
                .AppendLine("  , [ExclusionUserId] = @ExclusionUserId")
                .AppendLine("  , [ExclusionUserName] = @ExclusionUserName")
                .AppendLine("  , [RecordStatus] = @RecordStatus")
                .AppendLine("WHERE [Id] = @AccountId");

            await using var cn = _connectionProvider.GetConnection();
            await cn.OpenAsync();

            await using var command = new SqlCommand(query.ToString(), cn);
            command.Parameters.Clear();
            SetCommand(account, command);

            command.Parameters.AddWithValue("@AccountId", id);

            var rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        //---------------------DELETE---------------------//
        public async Task<bool> DeleteAsync(Guid accountId)
        {
            var query = new StringBuilder()
                .AppendLine("UPDATE [JaytechAppDB].[dbo].[Account] ")
                .AppendLine(" SET [RecordStatus] = 0 ")
                .AppendLine(" WHERE [Id] = @Id");

            await using var cn = _connectionProvider.GetConnection();
            await cn.OpenAsync();

            await using var command = new SqlCommand(query.ToString(), cn);
            command.Parameters.AddWithValue("@Id", accountId);

            var rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        //---------------------GET BY CNPJ---------------------//
        public async Task<List<Account>> GetByCnpjAsync(string cnpj)
        {
            var accounts = new List<Account>();
            await using var cn = _connectionProvider.GetConnection();
            await cn.OpenAsync();

            var query = new StringBuilder()
                .AppendLine("SELECT ")
                .AppendLine("   [Id]")
                .AppendLine("  ,[Name]")
                .AppendLine("  ,[CNPJ]")
                .AppendLine("  ,[Ativa]")
                .AppendLine("  ,[TemaPadrao]")
                .AppendLine("  ,[UrlLogo]")
                .AppendLine("  ,[UrlIcone]")
                .AppendLine("  ,[UrlImagemLogin]")
                .AppendLine("  ,[UrlImagemDashboard]")
                .AppendLine("  ,[CreationDate]")
                .AppendLine("  ,[CreationUserId]")
                .AppendLine("  ,[CreationUserName]")
                .AppendLine("  ,[ChangeDate]")
                .AppendLine("  ,[ChangeUserId]")
                .AppendLine("  ,[ChangeUserName]")
                .AppendLine("  ,[ExclusionDate]")
                .AppendLine("  ,[ExclusionUserId]")
                .AppendLine("  ,[ExclusionUserName]")
                .AppendLine("  ,[RecordStatus]")
                .AppendLine("FROM [JAYTECHAPPDB].[DBO].[Account]")
                .AppendLine("WHERE [CNPJ] = @Cnpj")
                .AppendLine("   AND [RecordStatus] = 1")
                .AppendLine("   AND [Ativa] = 1");

            using var command = new SqlCommand(query.ToString(), cn);
            command.Parameters.AddWithValue("@Cnpj", cnpj);

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                accounts.Add(ReaderAccount(reader));
            }
            return accounts;
        }

        //---------------------METODOS PRIVADOS---------------------//
        private static Account ReaderAccount(SqlDataReader reader)
        {
            return new Account
            {
                Id = reader.GetGuidValue("Id"),
                Name = reader.GetStringValue("Name"),
                CNPJ = reader.GetStringValue("CNPJ"),
                Ativa = reader.GetBoolean("Ativa"),
                TemaPadrao = reader.GetNullableString("TemaPadrao"),
                UrlLogo = reader.GetNullableString("UrlLogo"),
                UrlIcone = reader.GetNullableString("UrlIcone"),
                UrlImagemLogin = reader.GetNullableString("UrlImagemLogin"),
                UrlImagemDashboard = reader.GetNullableString("UrlImagemDashboard"),
                CreationDate = reader.GetDateTime("CreationDate"),
                CreationUserId = reader.GetGuid("CreationUserId"),
                CreationUserName = reader.GetString("CreationUserName"),
                ChangeDate = reader.GetNullableDateTime("ChangeDate"),
                ChangeUserId = reader.GetNullableGuid("ChangeUserId"),
                ChangeUserName = reader.GetNullableString("ChangeUserName"),
                ExclusionDate = reader.GetNullableDateTime("ExclusionDate"),
                ExclusionUserId = reader.GetNullableGuid("ExclusionUserId"),
                ExclusionUserName = reader.GetNullableString("ExclusionUserName"),
                RecordStatus = reader.GetBoolean("RecordStatus")
            };
        }

        private static void SetCommand(Account account, SqlCommand command)
        {
            command.Parameters.AddWithValue("@Id", account.Id);
            command.Parameters.AddWithValue("@Name", account.Name);
            command.Parameters.AddWithValue("@CNPJ", account.CNPJ);
            command.Parameters.AddWithValue("@Ativa", account.Ativa);
            command.Parameters.AddWithValue("@TemaPadrao", (object?)account.TemaPadrao ?? DBNull.Value);
            command.Parameters.AddWithValue("@UrlLogo", (object?)account.UrlLogo ?? DBNull.Value);
            command.Parameters.AddWithValue("@UrlIcone", (object?)account.UrlIcone ?? DBNull.Value);
            command.Parameters.AddWithValue("@UrlImagemLogin", (object?)account.UrlImagemLogin ?? DBNull.Value);
            command.Parameters.AddWithValue("@UrlImagemDashboard", (object?)account.UrlImagemDashboard ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreationDate", (object?)account.CreationDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreationUserId", (object?)account.CreationUserId ?? DBNull.Value);
            command.Parameters.AddWithValue("@CreationUserName", (object?)account.CreationUserName ?? DBNull.Value);
            command.Parameters.AddWithValue("@ChangeDate", (object?)account.ChangeDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@ChangeUserId", (object?)account.ChangeUserId ?? DBNull.Value);
            command.Parameters.AddWithValue("@ChangeUserName", (object?)account.ChangeUserName ?? DBNull.Value);
            command.Parameters.AddWithValue("@ExclusionDate", (object?)account.ExclusionDate ?? DBNull.Value);
            command.Parameters.AddWithValue("@ExclusionUserId", (object?)account.ExclusionUserId ?? DBNull.Value);
            command.Parameters.AddWithValue("@ExclusionUserName", (object?)account.ExclusionUserName ?? DBNull.Value);
            command.Parameters.AddWithValue("@RecordStatus", account.RecordStatus);
        }
    }
}