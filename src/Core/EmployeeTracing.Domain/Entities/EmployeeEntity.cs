using System.ComponentModel.DataAnnotations;
using EmployeeTracing.Domain.Entities.BaseEntities;
using EmployeeTracing.Domain.Entities.LookupEntities;
using EmployeeTracing.Domain.Enums;

namespace EmployeeTracing.Domain.Entities;

public class EmployeeEntity : BaseEntity
{ 
    public string? NameSurname { get; private set; }

    [DataType(DataType.EmailAddress)]
    public string? Email { get; private set; }

    [DataType(DataType.PhoneNumber)]
    public string? Phone { get; private set; }

    public Guid? DepartmentId { get; private set; }
    public DepartmentEntity? Department { get; private set; }
    public string? Address { get; private set; }
    public Title Title { get; private set; }
    public DateTime? HireDate { get; private set; }
    public DateTime? TerminationDate { get;private set; }
    public bool IsStudent {get; private set;}
    public string? University { get; private set; }
    public string? Major { get; private set; }
    public ICollection<DocumentEntity> Documents { get;  set; } =  new List<DocumentEntity>();
    public ICollection<DebitEntity>  Debits { get;  set; }= new List<DebitEntity>();
    public ICollection<LeaveEntity>  Leaves { get; set; }= new List<LeaveEntity>();

    private EmployeeEntity(
        Guid id,
        string nameSurname, 
        string email,
        string phone, 
        string? address, 
        Title title,
        DateTime? hireDate, 
        DateTime? terminationDate,
        bool isStudent, 
        string? university, 
        string? major)
    {
        Id = id;
        NameSurname = nameSurname;
        Email = email;
        Phone = phone;
        Address = address;
        Title = title;
        HireDate = hireDate;
        TerminationDate = terminationDate;
        IsStudent = isStudent;
        University = university;
        Major = major;
    }

    public static EmployeeEntity Create(Guid id,
        string nameSurname,
        string email,
        string phone,
        string? address,
        Title title,
        DateTime? hireDate,
        DateTime? terminationDate,
        bool isStudent,
        string? university,
        string? major, 
        Guid departmentId)
    {

        if (hireDate.HasValue && terminationDate.HasValue && terminationDate <= hireDate)
        {
            throw new ArgumentException("Termination date cannot be before hire date.");
            
        }
        return new EmployeeEntity(id,nameSurname,email,phone,address,title,hireDate,terminationDate,isStudent,university,major);

        
    }
}