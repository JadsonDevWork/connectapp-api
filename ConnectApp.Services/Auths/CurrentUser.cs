using ConnectApp.Domains.Auths;
using ConnectApp.Domains.Users;
using Credential;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using System.Security.Claims;

namespace ConnectApp.Services.Auths
{
    public class CurrentUser : IGetCredential
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUserRepository _userRepository;
        private readonly IMemoryCache _cache;

        private User? _cachedUser;

        public CurrentUser(IHttpContextAccessor httpContextAccessor, IUserRepository userRepository, IMemoryCache cache)
        {
            _httpContextAccessor = httpContextAccessor;
            _userRepository = userRepository;
            _cache = cache;
        }

        private async Task<User> LoadUserAsync()
        {
            Console.WriteLine("---- LoadUserAsync START ----");
            // Retorna do cache se disponível
            if (_cachedUser != null)
            {
                Console.WriteLine("CACHE REQUEST: _cachedUser");
                return _cachedUser;
            }
                

            var context = _httpContextAccessor.HttpContext;
            if (context?.User?.Identity?.IsAuthenticated != true)
                throw new Exception("Usuário não autenticado");



            // Tenta obter o userId do token JWT
            var userIdClaim = context.User.FindFirst("userId")?.Value
                           ?? context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;


            if (!Guid.TryParse(userIdClaim, out var userId))
                throw new Exception("userId inválido no token");

            var cacheKey = $"credentials_user:{userId}";

            Console.WriteLine($"CACHE KEY: {cacheKey}");
            if (_cache.TryGetValue(cacheKey, out User? cached) && cached != null)
            {
                Console.WriteLine("CACHE GLOBAL: IMemoryCache HIT");
                _cachedUser = cached;
                return cached;
            }
            Console.WriteLine("CACHE GLOBAL: MISS -> indo no BANCO");

            var user = await _userRepository.GetUserByIdCredentials(userId)
            ?? throw new Exception("Usuário não encontrado");

            // salva no cache global (entre requests)
            _cache.Set(cacheKey, user, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10),
                SlidingExpiration = TimeSpan.FromMinutes(2)
            });

            Console.WriteLine("CACHE GLOBAL: SET realizado com sucesso.");

            _cachedUser = user;
            return user;
        }
        public async Task<Credentials> GetAsync()
        {
            var user = await LoadUserAsync();

            return new Credentials(
                user.Id,
                user.Name,
                user.AccountId,
                user.AccountName,
                user.Roles
            );
        }


        public async Task<Guid> GetUserIdAsync() => (await LoadUserAsync()).Id;

        public async Task<Guid> GetAccountIdAsync() => (await LoadUserAsync()).AccountId;
    }
}

