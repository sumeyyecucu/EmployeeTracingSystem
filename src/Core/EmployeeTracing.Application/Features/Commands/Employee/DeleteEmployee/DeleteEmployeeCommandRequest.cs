using MediatR;

namespace EmployeeTracing.Application.Features.Commands.Employee.DeleteEmployee;

public class DeleteEmployeeCommandRequest : IRequest<bool>
{
    public Guid Id { get; set; }
    public string ConfirmationName { get; set; }
}