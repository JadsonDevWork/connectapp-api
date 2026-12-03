using ConnectApp.Api.Controllers.Base;
using ConnectApp.Domains.Users;
using ConnectApp.Services.Storage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConnectApp.Api.Controllers.Users
{
    [ApiController]
    [Route("users")]
    [Authorize]
    public class UserController : BaseController
    {
        private readonly IUserService _userService;
        
        private readonly IStorageService _storageService;
        public UserController(IUserService userService, IStorageService storageService)
        {
            _userService = userService;
            
            _storageService = storageService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateUserAsync([FromBody] UserParams userParams)
        {
            try
            {
                var result = await _userService.CreateUserAsync(userParams);
                return await CreatePostResponse(result);
            }
            catch (Exception ex)
            {

                return await CreateExceptionResponse(ex);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var result = await _userService.GetAllUsersAsync();
                return await CreateGetResponse(result);
            }
            catch (Exception ex)
            {

                return await CreateExceptionResponse(ex);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(Guid id)
        {
            try
            {
                var result = await _userService.GetUserByIdAsync(id);
                return await CreateGetResponse(result);
            }
            catch (Exception ex)
            {

                return await CreateExceptionResponse(ex);
            }
        }
        [HttpGet("/list/{id}")]
        public async Task<IActionResult> GetAccountById(Guid id)
        {
            try
            {
                var result = await _userService.GetUserByIdAsync(id);
                return await CreateGetResponse(result);
            }
            catch (Exception ex)
            {

                return await CreateExceptionResponse(ex);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUserById([FromBody] UserParams userParams, Guid id)
        {
            try
            {
                var result = await _userService.UpdateUserByIdAsync(id, userParams);
                return await CreateGetResponse(result);
            }
            catch (Exception ex)
            {
                return await CreateExceptionResponse(ex);
            }

        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUserById(Guid id)
        {
            try
            {
                var result = await _userService.DeleteUserByIdAsync(id);
                return await CreateGetResponse(result);
            }
            catch (Exception ex)
            {
                return await CreateExceptionResponse(ex);
            }
        }

        //[HttpPost("upload-avatar")]
        //public async Task<IActionResult> UploadAvatar([FromForm] UploadAvatarDto dto)
        //{
        //    // Validação básica: verifica se veio arquivo e se é maior que 0
        //    if (dto.Arquivo == null || dto.Arquivo.Length == 0)
        //        return BadRequest("Nenhum arquivo enviado.");

        //    // Busca o usuário no banco
        //    var usuario = await _context.Usuarios.FindAsync(dto.UsuarioId);
        //    if (usuario == null) return NotFound("Usuário não encontrado.");

        //    // --- A MÁGICA ACONTECE AQUI (Validado Microsoft) ---
        //    // Cria um fluxo de memória temporário
        //    using (var memoryStream = new MemoryStream())
        //    {
        //        // Copia o arquivo recebido para a memória
        //        await dto.Arquivo.CopyToAsync(memoryStream);

        //        // Converte para array de bytes e salva no objeto do usuário
        //        usuario.Avatar = memoryStream.ToArray();
        //        usuario.AvatarNome = dto.Arquivo.FileName;
        //    }
        //    // ----------------------------------------------------

        //    // Salva as alterações no banco
        //    await _context.SaveChangesAsync();

        //    return Ok(new { mensagem = "Avatar atualizado com sucesso!" });
        //}

    }
}
