using EmployeeTracing.Application.Features.Commands.Upload.GenericUpload;
using EmployeeTracing.Application.Features.Upload.Commands.GenericUpload;
using EmployeeTracing.Application.ServiceAbstractions;

namespace EmployeeTracing.Application.Features.Commands.Upload.UploadPhoto.InventoryPhoto;

public class UploadInventoryPhotoCommandHandler : UploadCommandHandler <UploadInventoryPhotoCommandRequest>
{
    public UploadInventoryPhotoCommandHandler(IUploadService uploadService, IServiceProvider serviceProvider) : base(uploadService, serviceProvider)
    {
    }
}