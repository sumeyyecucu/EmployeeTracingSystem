using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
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
    public Title? Title { get; private set; }
    [Column(TypeName = "date")]
    public DateTime? HireDate { get; private set; }
    [Column(TypeName = "date")]
    public DateTime? TerminationDate { get;private set; }
    public bool IsStudent {get; private set;}
    public bool IsStillWorking {get; private set;}
    public string? University { get; private set; }
    public string? Major { get; private set; }
    public string? Grade { get; private set; }
    public DateTime? GraduationDate { get; private set; }
    public ICollection<DocumentEntity>? Documents { get;  set; } =  new List<DocumentEntity>();
    public ICollection<DebitEntity>  Debits { get;  set; }= new List<DebitEntity>();
    public ICollection<LeaveEntity>  Leaves { get; set; }= new List<LeaveEntity>();

    private EmployeeEntity(
        Guid id,
        string nameSurname, 
        string email,
        string phone, 
        string? address, 
        Title? title,
        DateTime? hireDate, 
        DateTime? terminationDate,
        bool isStudent, 
        bool isStillWorking,
        string? university, 
        string? major,
        string? grade,
        DateTime? graduationDate,
        Guid? departmentId)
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
        IsStillWorking = isStillWorking;
        University = university;
        Major = major;
        Grade = grade;
        GraduationDate = graduationDate;
        DepartmentId = departmentId;
    }

    public static EmployeeEntity Create(Guid id,
        string nameSurname,
        string email,
        string phone,
        string? address,
        Title? title,
        DateTime? hireDate,
        DateTime? terminationDate,
        bool isStudent,
        bool isStillWorking,
        string? university,
        string? major,
        string? grade,
        DateTime? graduationDate,
        Guid? departmentId)
    {

        if (hireDate.HasValue && terminationDate.HasValue && terminationDate <= hireDate)
        {
            throw new ArgumentException("Termination date cannot be before hire date.");
            
        }
        var employee = new EmployeeEntity(id,nameSurname,email,phone,address,title,hireDate,
            terminationDate,isStudent,isStillWorking,university,major,grade,graduationDate,departmentId);
        return employee;

    }
    public void Update(string nameSurname,
        string email,
        string phone,
        string? address,
        Title? title,
        DateTime? hireDate,
        DateTime? terminationDate,
        bool isStudent,
        bool isStillWorking,
        string? university,
        string? major,
        string? grade,
        DateTime? graduationDate,
        Guid departmentId)
    {
        NameSurname = nameSurname;
        Email = email;
        Phone = phone;
        Address = address;
        Title = title;
        HireDate = hireDate;
        TerminationDate = terminationDate;
        IsStudent = isStudent;
        IsStillWorking = isStillWorking;
        University = university;
        Major = major;
        Grade = grade;
        GraduationDate = graduationDate;
        DepartmentId = departmentId;
    }
}