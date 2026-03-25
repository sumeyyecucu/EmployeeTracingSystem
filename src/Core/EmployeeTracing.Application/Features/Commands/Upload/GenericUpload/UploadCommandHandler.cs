using EmployeeTracing.Application.Features.Upload.Commands.GenericUpload;
using EmployeeTracing.Application.ServiceAbstractions;
using MediatR;

namespace EmployeeTracing.Application.Features.Commands.Upload.GenericUpload;

public class UploadCommandHandler<T> : IRequestHandler<T, UploadCommandResponse>
    where T : IUploadCommandRequest
{
    private readonly IUploadService _uploadService;
    private readonly IServiceProvider _serviceProvider;

    public UploadCommandHandler(IUploadService uploadService, IServiceProvider serviceProvider)
    {
        _uploadService = uploadService;
        _serviceProvider = serviceProvider;
    }

    public async Task<UploadCommandResponse> Handle(T request, CancellationToken cancellationToken)
    {
        await request.ValidateAsync(_serviceProvider, cancellationToken);
        var uploadedPaths = new List<string>();

        foreach (var file in request.Files)
        {
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!request.AllowedExtensions.Contains(ext))
                throw new InvalidOperationException($"'{ext}' uzantısı desteklenmiyor.");

            var path = await _uploadService.UploadAsync(file, request.Folder);
            uploadedPaths.Add(path);
        }

        await request.SaveToDatabaseAsync(uploadedPaths, _serviceProvider, cancellationToken);

        return new UploadCommandResponse
        {
            IsUpload = true,
            Paths = uploadedPaths
        };
    }
}
