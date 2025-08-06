using EmployeeTracing.Application.Features.Upload.Commands.UploadDocument;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace EmployeeTracing.Application.Features.Upload.Commands.UploadPhoto;

public class UploadPhotoCommandRequest : IRequest<UploadPhotoCommandResponse>
{
    public List<IFormFile> Photos { get; set; }
    public string Name { get; set; }
    public Guid InventoryId { get; set; }
    
    public UploadPhotoCommandRequest(List<IFormFile> photos, string name, Guid ınventoryId)
    {
        Photos = photos;
        Name = name;
        InventoryId = ınventoryId;
    }

   
}