using ConnectApp.Domains.Users.EnderecoEletronico;
using ConnectApp.Domains.Users.Enderecos;
using ConnectApp.Domains.Users.Telefones;
using Data.Sql;
using Microsoft.Data.SqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ConnectApp.Repositories.Users
{
    public class AddressRepository : IAddressRepository
    {

        private readonly IConnectionProvider _connectionProvider;

        public AddressRepository(IConnectionProvider connectionProvider)
        {
            _connectionProvider = connectionProvider;
        }

        private static StringBuilder QueryFull()
        {
            var query = new StringBuilder();
            query.AppendLine("   (");

            query.AppendLine("    [Id]");
            query.AppendLine("   ,[EnderecoCompleto]");
            query.AppendLine("   ,[Type]");
            query.AppendLine("   ,[Street]");
            query.AppendLine("   ,[Number]");
            query.AppendLine("   ,[Complement]");
            query.AppendLine("   ,[District]");
            query.AppendLine("   ,[City]");
            query.AppendLine("   ,[State]");
            query.AppendLine("   ,[Country]");
            query.AppendLine("   ,[ZipCode]");
            query.AppendLine("   ,[IsPrimary]");
            query.AppendLine("   ,[RecordStatus]");

            query.AppendLine("   ,[AccountId]");
            query.AppendLine("   ,[AccountName]");

            query.AppendLine("   ,[CreationDate]");
            query.AppendLine("   ,[CreationUserId]");
            query.AppendLine("   ,[CreationUserName]");

            query.AppendLine("   ,[ChangeDate]");
            query.AppendLine("   ,[ChangeUserId]");
            query.AppendLine("   ,[ChangeUserName]");

            query.AppendLine("   ,[ExclusionDate]");
            query.AppendLine("   ,[ExclusionUserId]");
            query.AppendLine("   ,[ExclusionUserName]");


            query.AppendLine(" ) ");

            return query;
        }
        public async Task InsertListAsync(Guid guid, IList<Address> addresses, SqlConnection connectionProvider, SqlTransaction transaction)
        {
            if (addresses == null || addresses.Count == 0)
                return;


            var query = new StringBuilder();
            var index = 0;

            query.AppendLine("INSERT INTO [JAYTECHAPPDB].[DBO].[Address]");
            query.AppendLine(QueryFull().ToString());
            query.AppendLine("   VALUES  ");
           
                foreach (var address in addresses)
                {
                    var isLast = index == addresses.Count - 1;


                    query.AppendLine("   (");




                    query.AppendLine($"    @Id{index}");
                    query.AppendLine($"   ,@EnderecoCompleto{index}");
                    query.AppendLine($"   ,@Type{index}");
                    query.AppendLine($"   ,@Street{index}");
                    query.AppendLine($"   ,@Number{index}");
                    query.AppendLine($"   ,@Complement{index}");
                    query.AppendLine($"   ,@District{index}");
                    query.AppendLine($"   ,@City{index}");
                    query.AppendLine($"   ,@State{index}");
                    query.AppendLine($"   ,@Country{index}");
                    query.AppendLine($"   ,@ZipCode{index}");
                    query.AppendLine($"   ,@IsPrimary{index}");
                    query.AppendLine($"   ,@RecordStatus{index}");

                    query.AppendLine($"   ,@AccountId{index}");
                    query.AppendLine($"   ,@AccountName{index}");

                    query.AppendLine($"   ,@CreationDate{index}");
                    query.AppendLine($"   ,@CreationUserId{index}");
                    query.AppendLine($"   ,@CreationUserName{index}");

                    query.AppendLine($"   ,@ChangeDate{index}");
                    query.AppendLine($"   ,@ChangeUserId{index}");
                    query.AppendLine($"   ,@ChangeUserName{index}");

                    query.AppendLine($"   ,@ExclusionDate{index}");
                    query.AppendLine($"   ,@ExclusionUserId{index}");
                    query.AppendLine($"   ,@ExclusionUserName{index}");

                    query.AppendLine(isLast ? ");" : "),");

                    index++;

                }
            try { 

                await using var command = new SqlCommand(query.ToString(), connectionProvider, transaction);

                SetListCommand(addresses, command);

                Console.WriteLine(query.ToString());
                var result = await command.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while creating the address.", ex);
            }
        }

        public  async Task UpdateListAsync(IList<Address> addresses, SqlConnection connectionProvider, SqlTransaction transaction)
        {
            if (addresses == null || addresses.Count == 0)
                return;

            var query = new StringBuilder();
            var index = 0;
            foreach (var address in addresses)
            {
                query.AppendLine("UPDATE [JAYTECHAPPDB].[DBO].[Address]");
                query.AppendLine("SET");

                query.AppendLine($"    [EnderecoCompleto]   = @EnderecoCompleto{index}");
                query.AppendLine($"   ,[Type]               = @Type{index}");
                query.AppendLine($"   ,[Street]             = @Street{index}");
                query.AppendLine($"   ,[Number]             = @Number{index}");
                query.AppendLine($"   ,[Complement]         = @Complement{index}");
                query.AppendLine($"   ,[District]           = @District{index}");
                query.AppendLine($"   ,[City]               = @City{index}");
                query.AppendLine($"   ,[State]              = @State{index}");
                query.AppendLine($"   ,[Country]            = @Country{index}");
                query.AppendLine($"   ,[ZipCode]            = @ZipCode{index}");
                query.AppendLine($"   ,[IsPrimary]          = @IsPrimary{index}");
                query.AppendLine($"   ,[RecordStatus]       = @RecordStatus{index}");

                query.AppendLine($"   ,[AccountId]          = @AccountId{index}");
                query.AppendLine($"   ,[AccountName]        = @AccountName{index}");

                query.AppendLine($"   ,[ChangeDate]         = @ChangeDate{index}");
                query.AppendLine($"   ,[ChangeUserId]       = @ChangeUserId{index}");
                query.AppendLine($"   ,[ChangeUserName]     = @ChangeUserName{index}");

                query.AppendLine($"   ,[ExclusionDate]      = @ExclusionDate{index}");
                query.AppendLine($"   ,[ExclusionUserId]    = @ExclusionUserId{index}");
                query.AppendLine($"   ,[ExclusionUserName]  = @ExclusionUserName{index}");

                query.AppendLine($"WHERE [Id] = @Id{index};");
                query.AppendLine();

                index++;
            }

            try
            {

                await using var command = new SqlCommand(query.ToString(), connectionProvider, transaction);

                SetListCommand(addresses, command);

                Console.WriteLine(query.ToString());
                var result = await command.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while creating the address.", ex);
            }
        }




        public async Task<bool> CreateAsync(Guid guid, Address address)
        {
            await using var cn = _connectionProvider.GetConnection();
            await cn.OpenAsync();
            using var transaction = cn.BeginTransaction();

            try
            {

                var query = new StringBuilder()
                    .AppendLine("INSERT INTO [JAYTECHAPPDB].[DBO].[Address]")
                    .AppendLine("   (")
                    .AppendLine("    [Id]")
                    .AppendLine("   ,[FullAddress]")
                    .AppendLine("   ,[Type]")
                    .AppendLine("   ,[Street]")
                    .AppendLine("   ,[Number]")
                    .AppendLine("   ,[Complement]")
                    .AppendLine("   ,[District]")
                    .AppendLine("   ,[City]")
                    .AppendLine("   ,[State]")
                    .AppendLine("   ,[Country]")
                    .AppendLine("   ,[ZipCode]")
                    .AppendLine("   ,[IsPrimary]")
                    .AppendLine("   ,[RecordStatus]")

                    .AppendLine("   ,[AccountId]")
                    .AppendLine("   ,[AccountName]")
                    .AppendLine("    ) ")
                    .AppendLine("   VALUES  ")
                    .AppendLine("   (")
                    .AppendLine("    @Id")
                    .AppendLine("   ,@EnderecoCompleto")
                    .AppendLine("   ,@Type")
                    .AppendLine("   ,@Street")
                    .AppendLine("   ,@Number")
                    .AppendLine("   ,@Complement")
                    .AppendLine("   ,@District")
                    .AppendLine("   ,@City")
                    .AppendLine("   ,@State")
                    .AppendLine("   ,@Country")
                    .AppendLine("   ,@ZipCode")
                    .AppendLine("   ,@IsPrimary")
                    .AppendLine("   ,@RecordStatus")

                    .AppendLine("   ,@AccountId")
                    .AppendLine("   ,@AccountName")
                    .AppendLine("     )");

                await using var command = new SqlCommand(query.ToString(), cn, transaction);
                SetCommand(address, command);
                await command.ExecuteNonQueryAsync();

                await transaction.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return false;
                throw new Exception("An error occurred while creating the address.", ex);
            }
        }
        private static void SetListCommand(IList<Address> addresses, SqlCommand command)
        {
            var index = 0;

            foreach (var address in addresses)
            {
                command.Parameters.Add(new SqlParameter($"@Id{index}", address.Id == Guid.Empty ? Guid.NewGuid() : address.Id));
                command.Parameters.Add(new SqlParameter($"@EnderecoCompleto{index}", address.EnderecoCompleto));
                command.Parameters.Add(new SqlParameter($"@Type{index}", address.Type ?? (object)DBNull.Value));
                command.Parameters.Add(new SqlParameter($"@Street{index}", address.Street));
                command.Parameters.Add(new SqlParameter($"@Number{index}", address.Number ?? (object)DBNull.Value));
                command.Parameters.Add(new SqlParameter($"@Complement{index}", address.Complement ?? (object)DBNull.Value));
                command.Parameters.Add(new SqlParameter($"@District{index}", address.District));
                command.Parameters.Add(new SqlParameter($"@City{index}", address.City ?? (object)DBNull.Value));
                command.Parameters.Add(new SqlParameter($"@State{index}", address.State));
                command.Parameters.Add(new SqlParameter($"@Country{index}", address.Country));
                command.Parameters.Add(new SqlParameter($"@ZipCode{index}", address.ZipCode));
                command.Parameters.Add(new SqlParameter($"@IsPrimary{index}", address.IsPrimary));
                command.Parameters.Add(new SqlParameter($"@RecordStatus{index}", address.RecordStatus));

                command.Parameters.Add(new SqlParameter($"@AccountId{index}", address.AccountId));
                command.Parameters.Add(new SqlParameter($"@AccountName{index}", address.AccountName ?? (object)DBNull.Value));

                command.Parameters.Add(new SqlParameter($"@CreationDate{index}", DateTime.UtcNow));
                command.Parameters.Add(new SqlParameter($"@CreationUserId{index}", address.CreationUserId));
                command.Parameters.Add(new SqlParameter($"@CreationUserName{index}", address.CreationUserName ?? (object)DBNull.Value));

                command.Parameters.Add(new SqlParameter($"@ChangeDate{index}", address.ChangeDate ?? (object)DBNull.Value));
                command.Parameters.Add(new SqlParameter($"@ChangeUserId{index}", address.ChangeUserId ?? (object)DBNull.Value));
                command.Parameters.Add(new SqlParameter($"@ChangeUserName{index}", address.ChangeUserName ?? (object)DBNull.Value));

                command.Parameters.Add(new SqlParameter($"@ExclusionDate{index}", address.ExclusionDate ?? (object)DBNull.Value));
                command.Parameters.Add(new SqlParameter($"@ExclusionUserId{index}", address.ExclusionUserId ?? (object)DBNull.Value));
                command.Parameters.Add(new SqlParameter($"@ExclusionUserName{index}", address.ExclusionUserName ?? (object)DBNull.Value));

                index++;
            }
        }

        private static void SetCommand(Address address, SqlCommand command)
        {
            command.Parameters.Add(new SqlParameter($"@Id", address.Id == Guid.Empty ? Guid.NewGuid() : address.Id));
            command.Parameters.Add(new SqlParameter($"@EnderecoCompleto", address.EnderecoCompleto));
            command.Parameters.Add(new SqlParameter($"@Type", address.Type ?? address.Type as object ?? DBNull.Value));
            command.Parameters.Add(new SqlParameter($"@Street", address.Street));
            command.Parameters.Add(new SqlParameter($"@Number", address.Number ?? (object)DBNull.Value));
            command.Parameters.Add(new SqlParameter($"@Complement ", address.Complement ?? (object)DBNull.Value));
            command.Parameters.Add(new SqlParameter($"@District ", address.District));
            command.Parameters.Add(new SqlParameter($"@City ", address.City ?? (object)DBNull.Value));
            command.Parameters.Add(new SqlParameter($"@State ", address.State));
            command.Parameters.Add(new SqlParameter($"@Country ", address.Country));
            command.Parameters.Add(new SqlParameter($"@ZipCode", address.ZipCode));
            command.Parameters.Add(new SqlParameter($"@IsPrimary ", address.IsPrimary));
            command.Parameters.Add(new SqlParameter($"@RecordStatus", address.RecordStatus));
            command.Parameters.Add(new SqlParameter($"@CreationDate", DateTime.UtcNow));
            command.Parameters.Add(new SqlParameter($"@CreationUserId", address.CreationUserId));
            command.Parameters.Add(new SqlParameter($"@CreationUserName", address.AccountName ?? (object)DBNull.Value));
            command.Parameters.Add(new SqlParameter($"@AccountId", address.AccountId));
            command.Parameters.Add(new SqlParameter($"@AccountName", address.AccountName ?? (object)DBNull.Value));
            command.Parameters.Add(new SqlParameter($"@ChangeDate", address.ChangeDate ?? (object)DBNull.Value));
            command.Parameters.Add(new SqlParameter($"@ChangeUserId", address.ChangeUserId ?? (object)DBNull.Value));
            command.Parameters.Add(new SqlParameter($"@ChangeUserName", address.ChangeUserName ?? (object)DBNull.Value));
            command.Parameters.Add(new SqlParameter($"@ExclusionDate", address.ExclusionDate ?? (object)DBNull.Value));
            command.Parameters.Add(new SqlParameter($"@ExclusionUserId", address.ExclusionUserId));
            command.Parameters.Add(new SqlParameter($"@ExclusionUserName", address.ExclusionUserName ?? (object)DBNull.Value));
        }
    }
}

