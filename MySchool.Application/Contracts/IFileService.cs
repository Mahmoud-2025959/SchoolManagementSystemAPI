using Microsoft.AspNetCore.Http;

namespace MySchool.Application.Contracts
{
    public interface IFileService
    {
        Task<string> UploadFileAsync(IFormFile file, string folder);
        Task<bool> DeleteFileAsync(string filePath);
    }
}
