using MediatR;

namespace EmployeeTracing.Application.Features.Commands.Document.DeleteDocument;

public class DeleteDocumentCommandRequest : IRequest<DeleteDocumentCommandResponse>
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; } 
    
}