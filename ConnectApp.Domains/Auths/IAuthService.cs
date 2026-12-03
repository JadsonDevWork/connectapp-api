using Results;

namespace ConnectApp.Domains.Auths
{
    public interface IAuthService
    {
        Task<Result<bool>> LoginExistsAsync(AuthCheck @params);
        Task<Result<AuthResult>> SignInAsync(AuthParams @params);
        //Task<Result<SignUpResult>> SignUpAsync(AccountParams accountParams);
        Task<Result<SignUpResult>> RegisterAsync(SignUpParams signUpParams);
        Task<Result<ValidateTokenResult>> ValidateTokenAsync(string request);
    }
}


