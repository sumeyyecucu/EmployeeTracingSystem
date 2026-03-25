using System.Text.Json.Serialization;
using EmployeeTracing.Application.Features.Commands.Upload.GenericUpload;
using EmployeeTracing.Application.Features.Upload.Commands.GenericUpload;
using EmployeeTracing.Application.Repositories;
using EmployeeTracing.Application.Repositories.DebitRepo;
using EmployeeTracing.Application.Repositories.PhotoRepo;
using EmployeeTracing.Domain.Entities.LookupEntities;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeTracing.Application.Features.Upload.Commands.UploadPhoto.DebitPhoto;

public class UploadDebitPhotoCommandRequest : IUploadCommandRequest
{
    public Guid DebitId { get; set; }
    public IEnumerable<IFormFile> Files { get; set; }
    [JsonIgnore]
    public string Folder => "DebitPhotos";
    [JsonIgnore]
    public List<string> AllowedExtensions => new() { ".jpg", ".jpeg", ".png" };
    public async Task ValidateAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        var employeeReadRepo = serviceProvider.GetRequiredService<IDebitReadRepo>();

        var debit = await employeeReadRepo.GetByIdAsync(DebitId);
        if (debit==null)
            throw new Exception("Debit not found.");
    }

    public async Task SaveToDatabaseAsync(List<string> uploadedPaths, IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        var repo = serviceProvider.GetRequiredService<IPhotoWriteRepo>();

        var photos = uploadedPaths.Select(path =>
            PhotoEntity.Create(Guid.NewGuid(), Path.GetFileName(path), path,DebitId, null)).ToList();

        await repo.AddRangeAsync(photos);
        await repo.SaveAsync();
    }
}