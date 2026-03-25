using EmployeeTracing.Application.Repositories.PhotoRepo;
using EmployeeTracing.Domain.Entities.LookupEntities;
using EmployeeTracing.Persistence.Context;

namespace EmployeeTracing.Persistence.Repositories.PhotoRepo;

public class PhotoWriteRepo : WriteRepo<PhotoEntity>, IPhotoWriteRepo
{
    public PhotoWriteRepo(EmployeeTracingDbContext context) : base(context)
    {
    }
}