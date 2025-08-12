using EmployeeTracing.Domain.Entities.BaseEntities;
using EmployeeTracing.Domain.Entities.LookupEntities;
using Microsoft.AspNetCore.Identity;

namespace EmployeeTracing.Domain.Entities;

public class AppUser : IdentityUser<string>
{
    public string NameSurname { get; set; }
    public bool? State { get; private set; }
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpirationDate { get; set; }
    public Guid? RoleId { get; private set; }
    public RoleEntity? Role { get; private set; }
    public Guid? DepartmentId { get; private set; }
    public DepartmentEntity? Department { get; set; }

    private AppUser(
        string? id,
        string? nameSurname,
        string? userName,
        string? email,
        string? phoneNumber,
        bool? state,
        Guid? departmentId) 
    {
        Id = id;
        NameSurname = nameSurname;
        UserName = userName;
        State = state;
        Email = email;
        PhoneNumber = phoneNumber;
        DepartmentId = departmentId;
    }

    public static AppUser Create(string? id,string? nameSurname, string  userName, string? email, string? phoneNumber, bool? state,
        Guid? departmentId)
    {
        return new AppUser(id,nameSurname, userName,email, phoneNumber, state, departmentId);
    }
}