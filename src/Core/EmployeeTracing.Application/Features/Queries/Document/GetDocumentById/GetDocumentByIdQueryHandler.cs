using EmployeeTracing.Application.Repositories.DocumentRepo;
using MediatR;

namespace EmployeeTracing.Application.Features.Queries.Document.GetDocumentById;

public class GetDocumentByIdQueryHandler : IRequestHandler<GetDocumentByIdQueryRequest, GetDocumentByIdQueryResponse>
{
    private readonly IDocumentReadRepo _documentReadRepo;

    public GetDocumentByIdQueryHandler(IDocumentReadRepo documentReadRepo)
    {
        _documentReadRepo = documentReadRepo;
    }

    public async Task<GetDocumentByIdQueryResponse> Handle(GetDocumentByIdQueryRequest request, CancellationToken cancellationToken)
    {
       var entity= await _documentReadRepo.GetByIdAsync(request.DocumentId);
       if (entity == null)
           throw new Exception("Document not found");
       return new GetDocumentByIdQueryResponse()
       {
           Title = entity.Title,
           FilePath = entity.FilePath,
           OriginalFileName = entity.OriginalFileName,
       };
    }
}