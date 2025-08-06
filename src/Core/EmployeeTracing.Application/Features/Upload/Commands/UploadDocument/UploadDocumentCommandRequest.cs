using MediatR;
using Microsoft.AspNetCore.Http;

namespace EmployeeTracing.Application.Features.Upload.Commands.UploadDocument;

public class UploadDocumentCommandRequest : IRequest <UploadDocumentCommandResponse>
{
    public Guid EmployeeId { get; set; }
    public List<IFormFile> Files { get; set; }
    public string Title { get; set; }

    public UploadDocumentCommandRequest(List<IFormFile> files, string title, Guid employeeId)
    {
        Files = files;
        Title = title;
        EmployeeId = employeeId;
    }

    
}