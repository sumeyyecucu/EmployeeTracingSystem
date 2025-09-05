using EmployeeTracing.Domain.Entities.BaseEntities;

namespace EmployeeTracing.Domain.Entities.LookupEntities;

public class DocumentEntity : BaseEntity
{ 
    public string? Title { get; private set; }
    public string FilePath { get;private set; }
    public string OriginalFileName { get; set; }

    public Guid EmployeeId { get;private set; }
    public EmployeeEntity? Employee { get;  set; }

    private DocumentEntity(Guid id,string? title, string filePath,string originalFileName,Guid employeeId)
    {
        Id = id;
        Title = title;
        FilePath = filePath;
        OriginalFileName = originalFileName;
        EmployeeId = employeeId;
        
    }

    public static DocumentEntity Create(Guid id,string? title,string filePath,string originalFileName,Guid employeeId)
    {
        return new DocumentEntity(id,title, filePath, originalFileName, employeeId);
    }
}