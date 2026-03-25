using EmployeeTracing.Application.Repositories.PhotoRepo;
using EmployeeTracing.Domain.Entities.LookupEntities;
using EmployeeTracing.Persistence.Context;

namespace EmployeeTracing.Persistence.Repositories.PhotoRepo;

public class PhotoReadRepo : ReadRepo<PhotoEntity>, IPhotoReadRepo
{
    public PhotoReadRepo(EmployeeTracingDbContext context) : base(context)
    {
    }
}