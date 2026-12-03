using ConnectApp.Domains.Accounts;
using ConnectApp.Domains.Auths;
using ConnectApp.Domains.Auths.Tokens;
using ConnectApp.Domains.Users;
using ConnectApp.Domains.Users.EnderecoEletronico;
using ConnectApp.Domains.Users.Enderecos;
using ConnectApp.Domains.Users.Telefones;
using ConnectApp.Services.Results;
using Credential;
using Helpers;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Results;
using System.Security.Claims;

namespace ConnectApp.Services.Auths
{
    public class AuthService : ResultService, IAuthService
    {
        private readonly IJwtTokenService _tokenService;
        private readonly IPhoneRepository _phoneRepository;
        private readonly IEmailRepository _emailRepository;
        private readonly IAddressRepository _addressRepository;
        private readonly IUserRepository _userRepository;
        private readonly IAuthRepository _authRepository;
        private readonly IAccountRepository _accountRepository;
       

        //private readonly ILogger<AuthService> _logger;

        public AuthService(
            IJwtTokenService tokenService,
            IUserRepository userRepository,
            IPhoneRepository phoneRepository,
            IEmailRepository emailRepository,
            IAddressRepository addressRepository,
            IAuthRepository authRepository,
            IAccountRepository accountRepository
            )
        //ILogger<AuthService> logger)
        {
            _tokenService = tokenService;
            _userRepository = userRepository;
            _authRepository = authRepository;
            _accountRepository = accountRepository;
            _phoneRepository = phoneRepository;
            _emailRepository = emailRepository;
            _addressRepository = addressRepository;
            //_logger = logger;
        }

        public async Task<Result<bool>> LoginExistsAsync(AuthCheck @params)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(@params.AccessKey))
                    return Failure<bool>("AccessKey não pode ser vazio");

                var existingUser = await _userRepository.GetUserByAccessKeyAsync(@params.AccessKey);


                bool loginExists = existingUser != null;
                string message = loginExists ? "Login já existe" : "Login disponível";

                return Success(loginExists, message);
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Erro ao verificar existência do login para {AccessKey}", @params.AccessKey);
                return Failure<bool>("Erro ao verificar disponibilidade do login", ex.Message);
            }
        }

        public async Task<Result<AuthResult>> SignInAsync(AuthParams @params)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(@params.AccessKey) || string.IsNullOrWhiteSpace(@params.Password))
                    return Failure<AuthResult>("AccessKey e senha são obrigatórios");

                var existingUser = await _authRepository.GetByUserAsync(@params.AccessKey);
                if (existingUser is null)
                {
                    // _logger.LogWarning("Tentativa de login com AccessKey não encontrado: {AccessKey}", @params.AccessKey);
                    return Failure<AuthResult>("Usuário ou senha inválidos");
                }

                //if (!_passwordHasher.VerifyPassword(@params.Password, existingUser.Password))
                //{
                //    // _logger.LogWarning("Tentativa de login com senha inválida para usuário: {UserId}", existingUser.Id);
                //    return Failure<AuthResult>("Usuário ou senha inválidos");
                //}

                if (!existingUser.RecordStatus)
                    return Failure<AuthResult>("Usuário desativado");

                var token = _tokenService.GenerateToken(existingUser);
                var expires = DateTime.UtcNow.AddHours(2);

                _ = Task.Run(async () => await UpdateLastAccessAsync(existingUser));
                
                // _logger.LogInformation("Login realizado com sucesso para usuário: {UserId}", existingUser.Id);
                return Success(AuthResult.Success(
                    token: token,
                    expires: expires,
                    userId: existingUser.Id,
                    userName: existingUser.Name,
                    accountId: existingUser.AccountId,
                    accountName: existingUser.AccountName!,
                    message: "Login realizado com sucesso"
                ));
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Erro durante autenticação para AccessKey: {AccessKey}", @params.AccessKey);
                return Failure<AuthResult>($"Erro interno durante autenticação:  {ex}");
            }
        }

        private async Task UpdateLastAccessAsync(User user)
        {
            try
            {
                if (user != null)
                {
                    user.LastAccess = DateTime.UtcNow;
                    user.AccessCount = (user.AccessCount ?? 0) + 1;
                    await _userRepository.UpdateLastAcess(user);
                    // _logger.LogDebug("Último acesso atualizado para usuário: {UserId}", user);
                }
            }
            catch (Exception)
            {
                //_logger.LogError(ex, "Erro ao atualizar último acesso do usuário: {UserId}", user);

            }
        }


        public async Task<Result<ValidateTokenResult>> ValidateTokenAsync(string request)
        {
            if (string.IsNullOrWhiteSpace(request))
                return Failure<ValidateTokenResult>("Token é obrigatório.");

            try
            {
                // 1) valida assinatura + expiração
                var principal = _tokenService.ValidateToken(request); // vamos criar

                // 2) extrai userId
                var userIdClaim = principal.FindFirst("userId")?.Value
                               ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (!Guid.TryParse(userIdClaim, out var userId))
                {
                    return Success(new ValidateTokenResult
                    {
                        Code = 200,
                        Error = false,
                        Message = "Token inválido.",
                    });
                }

                // 3) busca no banco (igual você faz no login)
                var user = await _userRepository.GetUserByIdAsync(userId);
                if (user is null || !user.RecordStatus)
                {
                    return Success(new ValidateTokenResult
                    {
                        Code = 200,
                        Error = false
                    });
                }

                var primaryEmail = user.Emails?.FirstOrDefault(a => a.IsPrimary)?.EmailAddress; // ou .Where(a => a.isPrimary).Select(a => a.Email).FirstOrDefault()
                // 4) retorna ok
                var x = Success(new ValidateTokenResult
                {
                    Token = request,
                    Expires = principal.FindFirst("exp") is not null
                        ? DateTimeOffset.FromUnixTimeSeconds(long.Parse(principal.FindFirst("exp")!.Value)).UtcDateTime
                        : null,
                    Code = 200,
                    Error = false,
                    id = user.Id,
                    name = user.Name,
                    AccountId = user.AccountId,
                    AccountName = user.AccountName,
                    avatar = user.Avatar,
                    status = user.RecordStatus.ToString(),

                    Message = "Token válido."
                });
                if (user.RecordStatus == true)
                {
                    x.Data.status = "Ativo";
                }
                else
                {
                    x.Data.status = "Desativado";
                }
                
                x.Data.email = primaryEmail;
                return x;
            }
            catch (SecurityTokenExpiredException)
            {
                return Success(new ValidateTokenResult
                {
                    Code = 200,
                    Error = false,
                    Message = "Token expirado."
                });
            }
            catch
            {
                return Success(new ValidateTokenResult
                {
                    Code = 200,
                    Error = false,
                    Message = "Token inválido."
                });
            }
        }


        public async Task<Result<SignUpResult>> RegisterAsync(SignUpParams signUpParams)
        {
            try
            {
                if (!Validation.CNPJValido(signUpParams.AccountParams.CNPJ))
                    return Failure<SignUpResult>("CNPJ inválido");

                var cleanedCnpj = Validation.LimparCNPJ(signUpParams.AccountParams.CNPJ);

                // 1️⃣ Cria conta
                var account = Account.Register(signUpParams.AccountParams);
                var createdAccount = await _accountRepository.CreateAsync(account);

                //if (!string.IsNullOrWhiteSpace(signUpParams.UserParams.Password))
                //    signUpParams.UserParams.HasPass = _passwordHasher.HashPassword(signUpParams.UserParams.Password);
               


                var user = User.Register(createdAccount.Id, createdAccount.Name,signUpParams.UserParams );


                await _userRepository.InsertByUserAsync(user);


                

                return Success(new SignUpResult
                {
                    Code = 200,
                    UserId = user.Id,
                    UserName = user.Name,
                    Login = user.AccessKey,
                    AccountId = createdAccount.Id,
                    AccountName = createdAccount.Name,
                    Cnpj = createdAccount.CNPJ
                });
            }
            catch (Exception ex)
            {
                return Failure<SignUpResult>($"Erro interno ao criar usuário: {ex.Message}");
            }
        } 
    }
}
