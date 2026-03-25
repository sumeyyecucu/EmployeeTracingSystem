using System.Text.Json.Serialization;
using EmployeeTracing.Application.Features.Upload.Commands.GenericUpload;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace EmployeeTracing.Application.Features.Commands.Upload.GenericUpload;

public interface IUploadCommandRequest : IRequest<UploadCommandResponse>
{
    [JsonIgnore]
    string Folder { get;  }

    [JsonIgnore]
    List<string> AllowedExtensions { get; }

    public IEnumerable<IFormFile> Files { get; set; }
    Task ValidateAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken);

    Task SaveToDatabaseAsync(List<string> uploadedPaths, IServiceProvider serviceProvider, CancellationToken cancellationToken);
}

