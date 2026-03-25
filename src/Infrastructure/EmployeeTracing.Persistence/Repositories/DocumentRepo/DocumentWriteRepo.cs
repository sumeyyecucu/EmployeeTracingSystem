using EmployeeTracing.Application.Repositories.DocumentRepo;
using EmployeeTracing.Domain.Entities.LookupEntities;
using EmployeeTracing.Persistence.Context;

namespace EmployeeTracing.Persistence.Repositories.DocumentRepo;

public class DocumentWriteRepo : WriteRepo<DocumentEntity>, IDocumentWriteRepo
{
    public DocumentWriteRepo(EmployeeTracingDbContext context) : base(context)
    {
    }
}