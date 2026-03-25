using EmployeeTracing.Application.Repositories.DocumentRepo;
using EmployeeTracing.Domain.Entities.LookupEntities;
using EmployeeTracing.Persistence.Context;

namespace EmployeeTracing.Persistence.Repositories.DocumentRepo;

public class DocumentReadRepo : ReadRepo<DocumentEntity>, IDocumentReadRepo 
{
    public DocumentReadRepo(EmployeeTracingDbContext context) : base(context)
    {
    }
}