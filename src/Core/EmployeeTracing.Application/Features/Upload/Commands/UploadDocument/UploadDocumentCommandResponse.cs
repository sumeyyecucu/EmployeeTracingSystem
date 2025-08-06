namespace EmployeeTracing.Application.Features.Upload.Commands.UploadDocument;

public class UploadDocumentCommandResponse
{
    public bool IsUpload { get; set; }
    public List<string> Paths { get; set; } = new();
}