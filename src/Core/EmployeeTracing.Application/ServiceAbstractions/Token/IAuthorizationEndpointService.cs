namespace EmployeeTracing.Application.ServiceAbstractions.Token;

public interface IAuthorizationEndpointService
{
    public Task AssignRoleEndpointAsync (string[] roles, string menu, string? permission, string code, Type type);
    public Task<List<string>?> GetRolesToEndpointAsync(string menu, string code);

}