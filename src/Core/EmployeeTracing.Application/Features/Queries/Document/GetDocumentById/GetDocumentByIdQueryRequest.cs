using MediatR;

namespace EmployeeTracing.Application.Features.Queries.Document.GetDocumentById;

public class GetDocumentByIdQueryRequest : IRequest<GetDocumentByIdQueryResponse>
{
    public Guid DocumentId { get; set; }
}