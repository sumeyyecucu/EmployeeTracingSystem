using EmployeeTracing.Application.Features.Commands.Upload.GenericUpload;
using EmployeeTracing.Application.Repositories.InventoryRepo;
using EmployeeTracing.Application.Repositories.PhotoRepo;
using EmployeeTracing.Domain.Entities.LookupEntities;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeTracing.Application.Features.Commands.Upload.UploadPhoto.InventoryPhoto;

public class UploadInventoryPhotoCommandRequest : IUploadCommandRequest
{
    public Guid InventoryId { get; set; }
    public  IEnumerable<IFormFile> Files { get; set; }
    public string Folder => "InventoryPhotos";
    public  List<string> AllowedExtensions => new() { ".jpg", ".jpeg", ".png" };
    public async Task ValidateAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        var inventoryReadRepo = serviceProvider.GetRequiredService<IInventoryReadRepo>();

        var inventory = await inventoryReadRepo.GetByIdAsync(InventoryId);
        if (inventory==null)
            throw new Exception("Inventory not found.");
    }

    public  async Task SaveToDatabaseAsync(List<string> uploadedPaths, IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        var repo = serviceProvider.GetRequiredService<IPhotoWriteRepo>();

        var photos = uploadedPaths.Select(path =>
            PhotoEntity.Create(Guid.NewGuid(), Path.GetFileName(path), path, null ,InventoryId )).ToList();

        await repo.AddRangeAsync(photos);
        await repo.SaveAsync();
    }
}