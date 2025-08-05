using Microsoft.AspNetCore.Http;

namespace EmployeeTracing.Application.Services;

public interface IUploadService
{
    Task<string> UploadAsync(IFormFile file, string folderName);
}