using EmployeeTracing.Application.Repositories.DocumentRepo;
using MediatR;

namespace EmployeeTracing.Application.Features.Commands.Document.DeleteDocument;

public class DeleteDocumentCommandHandler : IRequestHandler<DeleteDocumentCommandRequest, DeleteDocumentCommandResponse>
{
    private readonly IDocumentWriteRepo _documentWriteRepo;

    public DeleteDocumentCommandHandler(IDocumentWriteRepo documentWriteRepo)
    {
        _documentWriteRepo = documentWriteRepo;
    }

    public async Task<DeleteDocumentCommandResponse> Handle(DeleteDocumentCommandRequest request, CancellationToken cancellationToken)
    {
       await _documentWriteRepo.RemoveAsync(request.Id);
       await _documentWriteRepo.SaveAsync();
       
       return new DeleteDocumentCommandResponse()
       {
           IsSuccess = true
       };


    }
}