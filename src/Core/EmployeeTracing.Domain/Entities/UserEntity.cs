using EmployeeTracing.Domain.Entities.BaseEntities;
using EmployeeTracing.Domain.Entities.LookupEntities;

namespace EmployeeTracing.Domain.Entities;

public class UserEntity : BaseEntity, IEntity
{
    public string? PasswordHash { get; private set; } 
    public bool State { get; private set; }
    public Guid? RoleId { get; private set; }
    public RoleEntity? Role { get; private set; }
    private  UserEntity(string nameSurname, string email, string phone, string passwordHash, bool state) :base(nameSurname, email, phone)
    {
      
        PasswordHash = passwordHash;
        State = state;
    }
    
    public static UserEntity Create(string nameSurname, string email, string phone, string passwordHash, bool state)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new ArgumentException("Password hash cannot be empty");
        }
        return new UserEntity(nameSurname, email, phone, passwordHash, state);
    }
}