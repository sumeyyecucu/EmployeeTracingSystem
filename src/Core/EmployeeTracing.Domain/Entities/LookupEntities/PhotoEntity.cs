using EmployeeTracing.Domain.Entities.BaseEntities;

namespace EmployeeTracing.Domain.Entities.LookupEntities;

public class PhotoEntity : IEntity
{
    public Guid Id { get; set; }
    public string? Name { get;private set; }
    public string Path { get;private set; }
    public Guid? DebitId { get;private set; }
    public DebitEntity? Debit { get;private set; }

    private PhotoEntity(string? name, string path)
    {
        Name = name;
        Path = path;
    }

    public static PhotoEntity Create(string? name, string path)
    {
        return new PhotoEntity(name, path);
    }
}
