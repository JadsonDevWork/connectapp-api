using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace ConnectApp.Services.Storage
{
    public class LocalStorageService : IStorageService
    {
        private readonly IWebHostEnvironment _env;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public LocalStorageService(IWebHostEnvironment env, IHttpContextAccessor httpContextAccessor)
        {
            _env = env;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<string> SaveFileAsync(IFormFile file, string folderName)
        {
            // 1. Gera um nome único para não sobrescrever arquivos (Ex: avatar-guid.jpg)
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

            // 2. Define o caminho físico: C:\SeuProjeto\wwwroot\uploads\avatar
            var uploadPath = Path.Combine(_env.WebRootPath, "uploads", folderName);

            // Cria a pasta se não existir
            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            var filePath = Path.Combine(uploadPath, fileName);

            // 3. Salva o arquivo fisicamente no disco
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // 4. Retorna a URL para acesso (Ex: https://localhost:5000/uploads/avatar/img.jpg)
            // Isso facilita para o Front-end apenas colocar no <img src="...">
            var request = _httpContextAccessor.HttpContext.Request;
            var url = $"{request.Scheme}://{request.Host}/uploads/{folderName}/{fileName}";

            return url;
        }
    }
}