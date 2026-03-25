using EmployeeTracing.Application.ServiceAbstractions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace EmployeeTracing.Infrastructure.Services;

public class UploadService : IUploadService
{
    private readonly IWebHostEnvironment _env;

    public UploadService(IWebHostEnvironment env)
    {
        _env = env;
    }

    public async Task<string> UploadAsync(IFormFile file, string folderName)
    {
        if (file == null || file.Length == 0)
            throw new ArgumentException("Dosya geçersiz");

        var uploadsFolder = Path.Combine(_env.WebRootPath, folderName);
        Console.WriteLine($"WebRootPath: {_env.WebRootPath}");
        Console.WriteLine($"UploadsFolder: {uploadsFolder}");
        if (!Directory.Exists(uploadsFolder))
            Directory.CreateDirectory(uploadsFolder);

        var uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

        using (var fileStream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(fileStream);
        }

        return $"/{folderName}/{uniqueFileName}";
    }
}