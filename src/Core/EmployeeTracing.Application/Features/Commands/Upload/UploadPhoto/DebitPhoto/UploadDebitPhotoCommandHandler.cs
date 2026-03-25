using EmployeeTracing.Application.Features.Commands.Upload.GenericUpload;
using EmployeeTracing.Application.Features.Upload.Commands.GenericUpload;
using EmployeeTracing.Application.Features.Upload.Commands.UploadDocument;
using EmployeeTracing.Application.ServiceAbstractions;

namespace EmployeeTracing.Application.Features.Upload.Commands.UploadPhoto.DebitPhoto;

public class UploadDebitPhotoCommandHandler : UploadCommandHandler <UploadDebitPhotoCommandRequest>
{
    public UploadDebitPhotoCommandHandler(IUploadService uploadService, IServiceProvider serviceProvider) : base(uploadService, serviceProvider)
    {
    }
}