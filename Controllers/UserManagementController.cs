using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Sondagsskola.Models;


namespace Sondagsskola.Controllers;

[Authorize(Roles = "Administratör")]
public class UserManagementController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;

    public UserManagementController(
        UserManager<IdentityUser> userManager)
    {
        _userManager = userManager;
    }
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var teachers = await _userManager.GetUsersInRoleAsync("Lärare");
        return View(teachers.OrderBy(User => User.Email).ToList());
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateTeacherViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateTeacherViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var existingUser = await _userManager.FindByEmailAsync(model.Email);

        if (existingUser is not null)
        {
            ModelState.AddModelError(nameof(model.Email), "En användare med den e-postadressen finns redan.");
            return View(model);
        }

        var teacher = new IdentityUser
        {
            UserName = model.Email.Trim(),
            Email = model.Email.Trim(),
            EmailConfirmed = true
        };

        var createResult = await _userManager.CreateAsync(teacher, model.Password);
        if (!createResult.Succeeded)
        {
            foreach (var error in createResult.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        var roleResult = await _userManager.AddToRoleAsync(teacher, "Lärare");
        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(teacher);

            foreach (var error in roleResult.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }
    TempData["SuccessMessage"] = "Lärarkonton har skapats.";
        return RedirectToAction(nameof(Index));
    }
}