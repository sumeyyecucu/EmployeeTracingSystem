using EmployeeTracing.Domain.Entities.BaseEntities;

namespace EmployeeTracing.Domain.Entities.LookupEntities;

public class DocumentEntity : IEntity
{
    public Guid Id { get; set; }
    public string? Title { get; private set; }
    public string FilePath { get;private set; }
    public Guid EmployeeId { get;private set; }

    private DocumentEntity(string? title, string filePath)
    {
        Title = title;
        FilePath = filePath;
    }

    public static DocumentEntity Create(string? title, string filePath)
    {
        return new DocumentEntity(title, filePath);
    }
}