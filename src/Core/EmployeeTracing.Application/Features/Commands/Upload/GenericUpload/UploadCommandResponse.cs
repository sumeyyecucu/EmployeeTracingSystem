namespace EmployeeTracing.Application.Features.Upload.Commands.GenericUpload;

public class UploadCommandResponse
{
    
    
        public bool IsUpload { get; set; } 
        public List<string> Paths { get; set; } = new(); 
    

}