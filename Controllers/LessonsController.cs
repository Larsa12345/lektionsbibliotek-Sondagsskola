
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sondagsskola.Data;
using Sondagsskola.Models;
using Sondagsskola.Services;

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
    [RequestSizeLimit(105L * 1024L * 1024L)]
    [RequestFormLimits(
        MultipartBodyLengthLimit = 105L * 1024L * 1024L)]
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

        if (file is null || file.Length == 0)
        {
            ModelState.AddModelError(
                "file",
                "Välj en fil som inte är tom.");
        }
        else if (file.Length > LessonFileValidator.MaxFileSize)
        {
            ModelState.AddModelError(
                "file",
                "Filen får vara högst 100 MB.");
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

        var extension = Path.GetExtension(safeFileName);

        lesson.FileName = safeFileName;
        lesson.StoredFileName = $"{Guid.NewGuid():N}{extension}";
        lesson.ContentType = extension.ToLowerInvariant() switch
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

        _context.Lessons.Add(lesson);

        await _context.SaveChangesAsync(cancellationToken);

        return RedirectToAction(nameof(Create));
    }
}
