using EmployeeTracing.Application.Repositories.DocumentRepo;
using EmployeeTracing.Application.Services;
using EmployeeTracing.Domain.Entities.LookupEntities;
using MediatR;

namespace EmployeeTracing.Application.Features.UploadDocument.Commands;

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

        for (int i = 0; i < request.Files.Count; i++)
        {
            var path = await _uploadService.UploadAsync(request.Files[i], "documents");

            documents.Add(DocumentEntity.Create(Guid.NewGuid(),request.Title,path,request.EmployeeId));
            
        }

        await _documentWriteRepo.AddRangeAsync(documents);
        await _documentWriteRepo.SaveAsync();
        return new UploadDocumentCommandResponse()
        {
            IsUpload = true,
        };
    }
}
