using EmployeeTracing.Application.Dtos.User.Get;
using EmployeeTracing.Application.RequestDtos.User;

namespace EmployeeTracing.Application.Features.Queries.AppUser.GetAllUsers;

public class GetAllUsersQueryResponse
{
    public List<ListUser> Users { get; set; }
    public int TotalUsersCount { get; set; }
}