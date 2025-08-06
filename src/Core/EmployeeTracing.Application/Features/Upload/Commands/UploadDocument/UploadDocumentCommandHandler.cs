using EmployeeTracing.Application.Repositories.DocumentRepo;
using EmployeeTracing.Application.Services;
using EmployeeTracing.Domain.Entities.LookupEntities;
using MediatR;

namespace EmployeeTracing.Application.Features.Upload.Commands.UploadDocument;

public class UploadDocumentCommandHandler : IRequestHandler<UploadDocumentCommandRequest, UploadDocumentCommandResponse>
{
    private readonly IUploadService _uploadService;
    private readonly IDocumentWriteRepo _documentWriteRepo;

    public UploadDocumentCommandHandler(IUploadService uploadService, IDocumentWriteRepo documentWriteRepo) 
    
    {
        _uploadService = uploadService;
        _documentWriteRepo = documentWriteRepo;
    }
    public async Task<UploadDocumentCommandResponse> Handle(UploadDocumentCommandRequest request, CancellationToken cancellationToken)
    {

        var documents = new List<DocumentEntity>();
        var uploadedPaths = new List<string>();

        foreach (var file in request.Files)
        {
            var path = await _uploadService.UploadAsync(file, "documents");

            documents.Add(DocumentEntity.Create(
                Guid.NewGuid(),
                request.Title,
                path,
                request.EmployeeId));
            
            uploadedPaths.Add(path); 
        }

        await _documentWriteRepo.AddRangeAsync(documents);
        await _documentWriteRepo.SaveAsync();
        return new UploadDocumentCommandResponse()
        {
            IsUpload = true,
            Paths = uploadedPaths
        };
    }
}
