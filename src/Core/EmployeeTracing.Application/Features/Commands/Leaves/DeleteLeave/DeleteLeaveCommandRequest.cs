using MediatR;

namespace EmployeeTracing.Application.Features.Commands.Leaves.DeleteLeave;

public class DeleteLeaveCommandRequest : IRequest
{
    public Guid Id { get; set; }
}