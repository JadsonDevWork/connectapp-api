using ConnectApp.Domains.Auths;
using ConnectApp.Domains.Auths.Tokens;
using ConnectApp.Domains.Users;
using ConnectApp.Domains.Users.Results;
using ConnectApp.Services.Results;
using Credential;
using Results;

namespace ConnectApp.Services.Users
{
    public class UserService : ResultService, IUserService
    {        
        private readonly IUserRepository _userRepository;        
        private readonly IGetCredential _currentUser;       
        //private readonly IPasswordHasher _passwordHasher;      

        public UserService(IUserRepository userRepository,IGetCredential getCredential/*,IPasswordHasher passwordHasher*/)
        {
            _userRepository = userRepository;
            _currentUser = getCredential;
            //_passwordHasher = passwordHasher;
        }
        
        public async Task<Result<UserResult>> CreateUserAsync(UserParams userParams)
        {
            var credentials = await GetCredentialsAsync();

            //if (!string.IsNullOrWhiteSpace(userParams.Password))
            //    userParams.HasPass = _passwordHasher.HashPassword(userParams.Password);
            try
            {
                var user = User.Create(credentials, userParams);                
                await _userRepository.InsertByUserAsync(user);
                var userResult = UserResult.ToSearchUser(user);
                return Success(userResult);
            }
            catch (Exception ex)
            {                
                return Failure<UserResult>("Erro ao criar usuário", ex.Message);
            }
        }
       
        public async Task<Result<IList<UserResultList>>> GetAllUsersAsync()
        {
            var credentials = await GetCredentialsAsync();           

            try
            {
                var users = await _userRepository.GetUserByAccountId(credentials.AccountId);
                var result = UserResultList.ResultUserListSimple(users);
                return Success(result, "");
            }
            catch (Exception ex)
            {
                return Failure<IList<UserResultList>>("Erro ao listar usuários", ex.Message);
            }
        }

        public async Task<Result<UserResult>> GetUserByIdAsync(Guid id)
        {
            var credentials = await GetCredentialsAsync();
            try
            {
                
                var user = await _userRepository.GetUserByIdAsync(id);

                if (user.AccountId != credentials.AccountId)
                    return Failure<UserResult>("Erro Interno: Acesso Negado");

                if (user == null) return Failure<UserResult>("Usuário não encontrado");
                var userResult = UserResult.ToSearchUser(user);

                return Success(userResult);

            }
            catch (Exception ex)
            {
                return Failure<UserResult>("Erro ao buscar usuário", ex.Message);
            }
        }
        //public async Task<Result<IList<UserResult>>> GetByIdAsync(Guid id)
        //{
        //    try
        //    {
        //        var users = await _userRepository.GetUserByAccountId(id);

        //        var result = UserResult.ToSearchUsersList(users);

        //        return Success(result);

        //    }
        //    catch (Exception ex)
        //    {
        //        return Failure<IList<UserResult>>("Erro ao buscar usuário", ex.Message);
        //    }
        //}

        
        public async Task<Result<UserResult>> UpdateUserByIdAsync(Guid id, UserParams userParams)
        {
            var credential = await GetCredentialsAsync();
            try
            {
                

                var existing = await _userRepository.GetUserByIdAsync(id);
                if (existing == null)
                    return Failure<UserResult>("Usuário não encontrado");

                if (existing.AccountId != credential.AccountId)
                    return Failure<UserResult>("Erro Interno: Acesso Negado");

                existing.Update(userParams, credential);

                //if (!string.IsNullOrWhiteSpace(userParams.Password))
                //    existing.Password = _passwordHasher.HashPassword(userParams.Password);

                var updated = await _userRepository.UpdateUserAsync(existing);
                var userResult = UserResult.ToSearchUser(updated);

                return Success(userResult);
              
            }
            catch (Exception ex)
            {
                return Failure<UserResult>("Erro ao atualizar usuário", ex.Message);
            }
        }

       
       
        public async Task<Result<bool>> DeleteUserByIdAsync(Guid id)
        {
            var credentials = await GetCredentialsAsync();
            try
            {


                var existing = await _userRepository.GetUserByIdAsync(id);

                if (existing.AccountId != credentials.AccountId)
                    return Failure<bool>("Erro Interno: Acesso Negado");

                if (existing == null)
                    return Failure<bool>("Usuário não encontrado");

                existing.Delete(credentials);

                await _userRepository.UpdateUserAsync(existing);

                return Success(true, "Usuário excluído com sucesso");
            }
            catch (Exception ex)
            {
                return Failure<bool>("Erro ao excluir usuário", ex.Message);
            }
        }
        private async Task<Credentials> GetCredentialsAsync()
        {
            return await _currentUser.GetAsync();
        }

    }
}

