using EmployeeTracing.Application.Features.Upload.Commands.UploadDocument;
using EmployeeTracing.Application.Repositories.PhotoRepo;
using EmployeeTracing.Application.Services;
using EmployeeTracing.Domain.Entities.LookupEntities;
using MediatR;

namespace EmployeeTracing.Application.Features.Upload.Commands.UploadPhoto;
public class UploadPhotoCommandHandler : IRequestHandler<UploadPhotoCommandRequest, UploadPhotoCommandResponse>
{
    private readonly IUploadService _uploadService;
    private readonly IPhotoWriteRepo _photoWriteRepo;

    public UploadPhotoCommandHandler(IUploadService uploadService, IPhotoWriteRepo photoWriteRepo)
    {
        _uploadService = uploadService;
        _photoWriteRepo = photoWriteRepo;
    }

    public async Task<UploadPhotoCommandResponse> Handle(UploadPhotoCommandRequest request,
        CancellationToken cancellationToken)
    {
        var photos = new List<PhotoEntity>();
        var uploadedPaths = new List<string>();

        foreach (var file in request.Photos)
        {
            var path = await _uploadService.UploadAsync(file, "photos");

            photos.Add( PhotoEntity.Create(
                Guid.NewGuid(),
                request.Name,
                path,
                request.InventoryId
            ));
            uploadedPaths.Add(path);
        }

        await _photoWriteRepo.AddRangeAsync(photos);
        await _photoWriteRepo.SaveAsync();
        return new()
        {
            IsUpload = true,
            Paths = uploadedPaths,
        };
    }
}
       