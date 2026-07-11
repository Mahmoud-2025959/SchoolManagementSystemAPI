using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySchool.Application.Contracts;
using MySchool.Shared.Wrappers;

namespace MySchool.APi.Controllers
{
    [Authorize]
    public class FilesController : BaseController
    {
        private readonly IFileService _fileService;

        public FilesController(IFileService fileService)
        {
            _fileService = fileService;
        }

        [HttpPost("upload/{folder}")]
        public async Task<IActionResult> Upload(string folder, IFormFile file)
        {
            var filePath = await _fileService.UploadFileAsync(file, folder);
            return Ok(Success(new { FilePath = filePath }, BusinessCode.Created));
        }

        [HttpDelete]
        public async Task<IActionResult> Delete([FromQuery] string filePath)
        {
            var result = await _fileService.DeleteFileAsync(filePath);
            return Ok(Success(result, BusinessCode.Success));
        }
    }
}
