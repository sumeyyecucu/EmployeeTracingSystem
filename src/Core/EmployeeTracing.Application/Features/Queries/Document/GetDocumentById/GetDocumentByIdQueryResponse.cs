namespace EmployeeTracing.Application.Features.Queries.Document.GetDocumentById;

public class GetDocumentByIdQueryResponse
{
    public string? Title { get; set; }
    public string FilePath { get; set; }
    public string OriginalFileName { get; set; }
}