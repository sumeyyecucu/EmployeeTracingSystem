namespace EmployeeTracing.Application.Features.Upload.Commands.UploadPhoto;

public class UploadPhotoCommandResponse
{
    public bool IsUpload { get; set; }
    public List<string> Paths { get; set; } = new();
}