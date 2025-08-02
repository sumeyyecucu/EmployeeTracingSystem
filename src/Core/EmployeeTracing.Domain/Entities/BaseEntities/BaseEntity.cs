using System.ComponentModel.DataAnnotations;
using EmployeeTracing.Domain.Entities.LookupEntities;

namespace EmployeeTracing.Domain.Entities.BaseEntities;

public class BaseEntity : IEntity
{
    public Guid Id { get; set; }
    public string? NameSurname { get; private set; }

    [DataType(DataType.EmailAddress)]
    public string? Email { get; private set; }

    [DataType(DataType.PhoneNumber)]
    public string? Phone { get; private set; }

    public Guid DepartmentId { get; private set; }
    public DepartmentEntity? Department { get; private set; }

    
    protected  BaseEntity(string nameSurname, string? email, string? phone)
    {
        NameSurname = nameSurname;
        Email = email;
        Phone = phone;
    }

    
    public static BaseEntity Create(string? nameSurname, string? email, string? phone)
    {
        if (string.IsNullOrWhiteSpace(nameSurname))
            throw new ArgumentNullException(nameof(nameSurname), "NameSurname cannot be null or empty");

        if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(phone))
            throw new ArgumentException("At least one of the contact information (email or phone) must be provided.");

        return new BaseEntity(nameSurname, email, phone);
    }
}
