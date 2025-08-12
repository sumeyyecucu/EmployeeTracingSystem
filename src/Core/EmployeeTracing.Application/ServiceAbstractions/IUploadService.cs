using Microsoft.AspNetCore.Http;

namespace EmployeeTracing.Application.ServiceAbstractions;

public interface IUploadService
{
    Task<string> UploadAsync(IFormFile file, string folderName);
}