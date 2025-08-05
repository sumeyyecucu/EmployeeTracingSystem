using EmployeeTracing.Domain.Entities.BaseEntities;
using EmployeeTracing.Domain.Entities.LookupEntities;

namespace EmployeeTracing.Domain.Entities;

public class UserEntity : BasePerson
{
    public string? PasswordHash{ get; private set; } 
    public bool State { get; private set; }
    public Guid? RoleId { get; private set; }
    public RoleEntity? Role { get; private set; }
    private  UserEntity(
        Guid id,
        string nameSurname,
        string email, 
        string phone,
        string passwordHash,
        //Guid departmentId,
        bool state) :base(id,nameSurname, email, phone)
    {
       
        PasswordHash = passwordHash;
        State = state;
    }
    
    public static UserEntity Create(Guid id, string nameSurname, string email, string phone, string password, bool state)
    {
        //if (string.IsNullOrWhiteSpace(password))
        //{
        //    throw new ArgumentException("Password hash cannot be empty");
        //}
        return new UserEntity(id,nameSurname, email, phone, password, state);
    }
}