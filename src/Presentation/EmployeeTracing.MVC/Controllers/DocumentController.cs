using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using EmployeeTracing.Application.Attributes;
using EmployeeTracing.Application.Features.Commands.Document.DeleteDocument;
using EmployeeTracing.Application.Features.Queries.Document.GetDocumentById;
using EmployeeTracing.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;

namespace EmployeeTracing.MVC.Controllers;


    public class DocumentController : Controller
    {
        private readonly IMediator _mediator;
        private readonly IWebHostEnvironment _env;
        private readonly FileExtensionContentTypeProvider _contentTypes = new();
        
        public DocumentController(IMediator mediator, IWebHostEnvironment env)
        {
            _mediator = mediator;
            _env = env;
        }

        // /Document/delete/{docId}
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuthorizeDefinition (Menu = "Doküman", Action = ActionType.Deleting , Definition = "Doküman Sil",  PermissionKey = "Document.Delete")]
        public async Task<IActionResult> Delete( DeleteDocumentCommandRequest request)
        {
            var resp = await _mediator.Send(request);
            if (!resp.IsSuccess)
            {
                TempData["Error"] = resp.Message ?? "Silme başarısız.";
            }

            // Detay sayfasına geri dön; liste DB'den yeniden çekilsin
            return RedirectToAction("Details", "Employees", new { id =  request.EmployeeId });
        }
        
        [HttpGet]
        [AuthorizeDefinition (Menu = "Doküman", Action = ActionType.Reading , Definition = "Doküman Görüntüle",  PermissionKey = "Document.Preview")]
        public async Task<IActionResult> PreviewDocument([FromRoute] Guid id)
        {
            var doc = await _mediator.Send(new GetDocumentByIdQueryRequest { DocumentId = id });
            if (doc is null) return NotFound();

            var physical = ResolvePhysicalPath(doc.FilePath);      // FilePath -> fiziksel yol
            if (!System.IO.File.Exists(physical)) return NotFound();

            if (!_contentTypes.TryGetContentType(physical, out var contentType))
                contentType = "application/octet-stream";

            // Tarayıcı tab başlığı / indirilecek ad için Title + uzantı
            var fileName = BuildNiceFileName(doc.Title, physical);

            Response.Headers["Content-Disposition"] = $"inline; filename=\"{fileName}\"";
            return PhysicalFile(physical, contentType, enableRangeProcessing: true);
        }
        

    private string ResolvePhysicalPath(string filePath)
    {
        
        if (!string.IsNullOrWhiteSpace(filePath) && (filePath.StartsWith("/") || filePath.StartsWith("~/")))
        {
            var rel = filePath.TrimStart('~', '/').Replace('/', Path.DirectorySeparatorChar);
            return Path.Combine(_env.WebRootPath, rel);
        }

        // Yoksa absolute path ya da ContentRoot'a göre göreli olabilir
        return Path.IsPathRooted(filePath) ? filePath : Path.Combine(_env.ContentRootPath, filePath);
    }

    private string BuildNiceFileName(string? title, string physicalPath)
    {
        var ext = Path.GetExtension(physicalPath) ?? "";
        var baseName = string.IsNullOrWhiteSpace(title)
            ? Path.GetFileNameWithoutExtension(physicalPath)
            : title.Trim();

        baseName = Regex.Replace(baseName, @"[^\w\-. ]+", "_");
        return baseName + ext;
    }
        
    }

