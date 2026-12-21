
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Scotty_Care.Data;
using Scotty_Care.Models;
using Scotty_Care.Models.ViewModels;
using System.Security.Claims;

namespace Scotty_Care.Controllers
{
    [Authorize(Roles = "Owner")]
    public class DocumentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        private string? OwnerId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        private readonly string[] allowedExtensions =
            { ".pdf", ".jpg", ".jpeg", ".png" };

        public DocumentsController(
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [HttpGet]
        public async Task<IActionResult> AddDocument(int scootyId)
        {
            var scooty = await _context.Scooties.FirstOrDefaultAsync(
                s => s.Id == scootyId && s.OwnerId == OwnerId);

            if (scooty == null)
                return NotFound();

            ViewBag.ScootyName = $"{scooty.Company} {scooty.Model}";

            return View(new DocumentViewModel
            {
                ScootyId = scootyId
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddDocument(
            DocumentViewModel input)
        {
            var scooty = await _context.Scooties.FirstOrDefaultAsync(
                s => s.Id == input.ScootyId && s.OwnerId == OwnerId);

            if (scooty == null)
                return NotFound();

            ViewBag.ScootyName = $"{scooty.Company} {scooty.Model}";

            if (input.DocumentFile == null ||
                input.DocumentFile.Length == 0)
            {
                ModelState.AddModelError(
                    nameof(input.DocumentFile),
                    "Please select a document file.");
            }
            else
            {
                var extension = Path.GetExtension(
                    input.DocumentFile.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError(
                        nameof(input.DocumentFile),
                        "Only PDF, JPG, JPEG and PNG files are allowed.");
                }

                if (input.DocumentFile.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError(
                        nameof(input.DocumentFile),
                        "File size must not exceed 5 MB.");
                }
            }

            if (!ModelState.IsValid)
                return View(input);

            var file = input.DocumentFile!;
            var fileExtension = Path.GetExtension(file.FileName)
                .ToLowerInvariant();

            var storedFileName =
                $"{Guid.NewGuid():N}{fileExtension}";

            var folderPath = Path.Combine(
                _environment.ContentRootPath,
                "PrivateDocuments");

            Directory.CreateDirectory(folderPath);

            var filePath = Path.Combine(
                folderPath, storedFileName);

            try
            {
                using (var stream = new FileStream(
                    filePath, FileMode.CreateNew))
                {
                    await file.CopyToAsync(stream);
                }

                var document = new ScootyDocument
                {
                    ScootyId = input.ScootyId,
                    DocumentName = input.DocumentName.Trim(),
                    DocumentType = input.DocumentType,
                    OriginalFileName = Path.GetFileName(file.FileName),
                    StoredFileName = storedFileName,
                    ExpiryDate = input.ExpiryDate,
                    UploadedAt = DateTime.Now
                };

                _context.ScootyDocuments.Add(document);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] =
                    "Document uploaded successfully!";

                return RedirectToAction(
                    nameof(MyDocuments),
                    new { scootyId = input.ScootyId });
            }
            catch
            {
                if (System.IO.File.Exists(filePath))
                    System.IO.File.Delete(filePath);

                throw;
            }
        }

        public async Task<IActionResult> MyDocuments(int scootyId)
        {
            var scooty = await _context.Scooties.FirstOrDefaultAsync(
                s => s.Id == scootyId && s.OwnerId == OwnerId);

            if (scooty == null)
                return NotFound();

            ViewBag.Scooty = scooty;

            var documents = await _context.ScootyDocuments
                .Where(d => d.ScootyId == scootyId)
                .OrderByDescending(d => d.UploadedAt)
                .ToListAsync();

            return View(documents);
        }

        public async Task<IActionResult> DownloadDocument(int id)
        {
            var document = await _context.ScootyDocuments
                .Include(d => d.Scooty)
                .FirstOrDefaultAsync(d =>
                    d.Id == id &&
                    d.Scooty != null &&
                    d.Scooty.OwnerId == OwnerId);

            if (document == null)
                return NotFound();

            var folderPath = Path.Combine(
                _environment.ContentRootPath,
                "PrivateDocuments");

            var filePath = Path.Combine(
                folderPath, document.StoredFileName);

            if (!System.IO.File.Exists(filePath))
                return NotFound("Document file not found.");

            var extension = Path.GetExtension(
                document.StoredFileName).ToLowerInvariant();

            var contentType = extension switch
            {
                ".pdf" => "application/pdf",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };

            return PhysicalFile(
                filePath,
                contentType,
                document.OriginalFileName);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteDocument(int id)
        {
            var document = await _context.ScootyDocuments
                .Include(d => d.Scooty)
                .FirstOrDefaultAsync(d =>
                    d.Id == id &&
                    d.Scooty != null &&
                    d.Scooty.OwnerId == OwnerId);

            if (document == null)
                return NotFound();

            int scootyId = document.ScootyId;

            var filePath = Path.Combine(
                _environment.ContentRootPath,
                "PrivateDocuments",
                document.StoredFileName);

            _context.ScootyDocuments.Remove(document);
            await _context.SaveChangesAsync();

            if (System.IO.File.Exists(filePath))
                System.IO.File.Delete(filePath);

            TempData["SuccessMessage"] =
                "Document deleted successfully!";

            return RedirectToAction(
                nameof(MyDocuments),
                new { scootyId });
        }
    }
}

