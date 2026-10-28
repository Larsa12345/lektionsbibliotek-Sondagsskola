
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sondagsskola.Data;
using Sondagsskola.Models;
using Sondagsskola.Services;
using System.Security.Claims;

namespace Sondagsskola.Controllers;

[Authorize]
public class LessonsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly LessonFileValidator _fileValidator;

    public LessonsController(
        ApplicationDbContext context,
        LessonFileValidator fileValidator)
    {
        _context = context;
        _fileValidator = fileValidator;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? searchString,
        string? ageGroup,
        CancellationToken cancellationToken)
    {
        var query = _context.Lessons.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            var search = searchString.Trim();

            query = query.Where(lesson =>
                lesson.Title.Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(ageGroup))
        {
            query = query.Where(lesson =>
                lesson.AgeGroup == ageGroup);
        }

        ViewData["SearchString"] = searchString;
        ViewData["AgeGroup"] = ageGroup;

        var lessons = await query
            .OrderByDescending(lesson => lesson.DateAdded)
            .ToListAsync(cancellationToken);

        return View(lessons);
    }
    
    [HttpGet]
    public async Task<IActionResult> Details(
        int id,
        CancellationToken cancellationToken)
    {
        var lesson = await _context.Lessons
            .AsNoTracking()
            .FirstOrDefaultAsync(lesson => lesson.Id == id, cancellationToken);

        if (lesson is null)
        {
            return NotFound();
        }

        return View(lesson);
    }
    [HttpGet]
    public async Task<IActionResult> Download(
        int id,
        CancellationToken cancellationToken)
    {
        var lesson = await _context.Lessons
            .AsNoTracking()
            .FirstOrDefaultAsync(lesson => lesson.Id == id, cancellationToken);

        if (lesson is null)
        {
            return NotFound();
        }

        return File(
            lesson.FileContent,
            lesson.ContentType,
            lesson.FileName);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new Lesson());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(110L * 1024L * 1024L)]
    [RequestFormLimits(
        MultipartBodyLengthLimit = 110L * 1024L * 1024L)]
    public async Task<IActionResult> Create(
        Lesson lesson,
        IFormFile? file,
        CancellationToken cancellationToken)
    {
        ModelState.Remove(nameof(Lesson.FileName));
        ModelState.Remove(nameof(Lesson.StoredFileName));
        ModelState.Remove(nameof(Lesson.ContentType));
        ModelState.Remove(nameof(Lesson.FileSize));
        ModelState.Remove(nameof(Lesson.FileContent));
        ModelState.Remove(nameof(Lesson.DateAdded));
        ModelState.Remove(nameof(Lesson.TeacherName));
        ModelState.Remove(nameof(Lesson.TeacherId));

        if (file is null )
        {
            ModelState.AddModelError(
                "file",
                "Välj en fil att ladda upp.");
        }
        else
        {
            var extension = Path.GetExtension(file.FileName);

            if (!extension.Equals(".pdf", StringComparison.OrdinalIgnoreCase) &&
               !extension.Equals(".ppt", StringComparison.OrdinalIgnoreCase) &&
               !extension.Equals(".pptx", StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError(
                   "file",
                   "Filtypen stöds inte. Välj en PDF-, PPT- eller PPTX-fil.");
            }
            else if (file.Length == 0)
            {
                ModelState.AddModelError(
                   "file",
                   "Filen får inte vara tom.");
            }
            else if (file.Length > LessonFileValidator.MaxFileSize)
            {
               ModelState.AddModelError(
                  "file",
                  "Filen får vara högst 100 MB.");
            }
        }

        if (!ModelState.IsValid)
        {
            return View(lesson);
        }

        await using var stream = file!.OpenReadStream();

        var validation = _fileValidator.Validate(
            file.FileName,
            stream);

        if (!validation.IsValid)
        {
            ModelState.AddModelError(
                "file",
                validation.ErrorMessage ?? "Filen kunde inte godkännas.");

            return View(lesson);
        }

        await using var memoryStream = new MemoryStream();

        await file.CopyToAsync(memoryStream, cancellationToken);

        var safeFileName = Path.GetFileName(
            file.FileName.Replace('\\', '/'));

        if (safeFileName.Length > 225)
        {
            safeFileName = safeFileName[^225..];
        }

        var safeExtension = Path.GetExtension(safeFileName);

        lesson.FileName = safeFileName;
        lesson.StoredFileName = $"{Guid.NewGuid():N}{safeExtension}";
        lesson.ContentType = safeExtension.ToLowerInvariant() switch
        {
            ".pdf" => "application/pdf",
            ".ppt" => "application/vnd.ms-powerpoint",
            ".pptx" => "application/vnd.openxmlformats-officedocument.presentationml.presentation",
            _ => "application/octet-stream"
        };

        lesson.FileSize = memoryStream.Length;
        lesson.FileContent = memoryStream.ToArray();
        lesson.DateAdded = DateTime.Now;
        lesson.TeacherName = User.Identity?.Name ?? "Okänd lärare";
        lesson.TeacherId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        _context.Lessons.Add(lesson);

        await _context.SaveChangesAsync(cancellationToken);

        return RedirectToAction(nameof(Create));
    }

    [HttpPost]
    [Authorize(Roles = "Administratör,Lärare")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        var lesson = await _context.Lessons
            .FirstOrDefaultAsync(lesson => lesson.Id == id, cancellationToken);

        if (lesson is null)
        {
            return NotFound();
        }

        if (!User.IsInRole("Administratör"))
       {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(currentUserId) ||
                string.IsNullOrEmpty(lesson.TeacherId) ||
                lesson.TeacherId != currentUserId)
            {
                return Forbid();
            }
        }

        _context.Lessons.Remove(lesson);

        await _context.SaveChangesAsync(cancellationToken);

        return RedirectToAction(nameof(Index));
    }
}
