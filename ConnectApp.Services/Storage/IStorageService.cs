using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConnectApp.Services.Storage
{
    public interface IStorageService
    {
        Task<string> SaveFileAsync(IFormFile file, string folderName);
    }
}
