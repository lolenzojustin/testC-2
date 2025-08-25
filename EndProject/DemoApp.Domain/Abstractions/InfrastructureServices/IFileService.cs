using DemoApp.Domain.Models.Files;
using Microsoft.AspNetCore.Http;

namespace DemoApp.Domain.Abstractions.InfrastructureServices
{
    public interface IFileService
    {
        Task<FileInfoModel> UploadFile(IFormFile file, string folderName);
        void Delete(string imageUrl);
    }
}
