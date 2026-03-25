using EmployeeTracing.Application.Features.Commands.Upload.GenericUpload;
using EmployeeTracing.Application.Features.Upload.Commands.GenericUpload;
using EmployeeTracing.Application.ServiceAbstractions;

namespace EmployeeTracing.Application.Features.Upload.Commands.UploadDocument;

public class UploadDocumentCommandHandler :  UploadCommandHandler<UploadDocumentCommandRequest>
{
    public UploadDocumentCommandHandler(IUploadService uploadService, IServiceProvider serviceProvider) 
        : base(uploadService, serviceProvider)
    {
    }
}