using System.Text.Json.Serialization;
using EmployeeTracing.Application.Features.Commands.Upload.GenericUpload;
using EmployeeTracing.Application.Features.Upload.Commands.GenericUpload;
using EmployeeTracing.Application.Repositories;
using EmployeeTracing.Application.Repositories.DocumentRepo;
using EmployeeTracing.Application.Repositories.EmployeeRepo;
using EmployeeTracing.Domain.Entities.LookupEntities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeTracing.Application.Features.Upload.Commands.UploadDocument;

public class UploadDocumentCommandRequest : IUploadCommandRequest
{
    public Guid EmployeeId { get; set; }
    public string Title { get; set; }

    public IEnumerable<IFormFile> Files { get; set; }

    public string Folder => "Documents";

    public List<string> AllowedExtensions => new() { ".pdf",".docx" };

    public async  Task ValidateAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken)
    {
        var employeeReadRepo = serviceProvider.GetRequiredService<IEmployeeReadRepo>();

        var employee = await employeeReadRepo.GetByIdAsync(EmployeeId);
        if (employee==null)
            throw new Exception("Employee not found.");
    }
    

    public async Task SaveToDatabaseAsync(List<string> uploadedPaths, IServiceProvider serviceProvider,
        CancellationToken cancellationToken)
    {
        var repo = serviceProvider.GetRequiredService<IDocumentWriteRepo>();

        var documents = uploadedPaths
            .Select((path, index) =>
            {
                var originalName = Files.ElementAt(index).FileName; // IFormFile'den alıyoruz
                return DocumentEntity.Create(
                    Guid.NewGuid(),
                    Path.GetFileName(path), // fiziksel isim (GUIDli olan)
                    path,
                    originalName,
                    EmployeeId
                               // kullanıcının gördüğü isim
                );
            })
            .ToList();

        await repo.AddRangeAsync(documents);
        await repo.SaveAsync();
    }

}


 