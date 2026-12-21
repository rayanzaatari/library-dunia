using LibrarySystem.Infrastructure.Identity;
using LibrarySystem.Web.Models.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Web.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public class UsersController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UsersController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _userManager.Users.ToListAsync();
        var model = new List<UserListViewModel>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);

            model.Add(new UserListViewModel
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                Role = string.Join(", ", roles),
                IsActive = user.IsActive
            });
        }

        return View(model);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateUserViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = new ApplicationUser
        {
            FullName = model.FullName,
            UserName = model.Email,
            Email = model.Email,
            IsActive = true
        };

        var result = await _userManager.CreateAsync(user, model.Password);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(model);
        }

        var roleResult = await _userManager.AddToRoleAsync(
            user, AppRoles.Librarian);

        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);

            foreach (var error in roleResult.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeRole(string id, string role)
    {
        var user = await _userManager.FindByIdAsync(id);

        if (user == null || !AppRoles.All.Contains(role))
            return NotFound();

        var currentUserId = _userManager.GetUserId(User);

        if (id == currentUserId && role != AppRoles.Admin)
        {
            TempData["Message"] = "You cannot demote your own account.";
            return RedirectToAction(nameof(Index));
        }

        var oldRoles = await _userManager.GetRolesAsync(user);

        if (oldRoles.Contains(role))
            return RedirectToAction(nameof(Index));

        var removeResult = await _userManager.RemoveFromRolesAsync(user, oldRoles);

        if (!removeResult.Succeeded)
        {
            TempData["Message"] = "Could not update the user's role.";
            return RedirectToAction(nameof(Index));
        }

        var addResult = await _userManager.AddToRoleAsync(user, role);

        if (!addResult.Succeeded)
        {
            await _userManager.AddToRolesAsync(user, oldRoles);
            TempData["Message"] = "Could not update the user's role.";
        }
        else
        {
            TempData["Message"] = "User role updated successfully.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(string id)
    {
        var user = await _userManager.FindByIdAsync(id);

        if (user == null)
            return NotFound();

        if (id == _userManager.GetUserId(User))
        {
            TempData["Message"] = "You cannot deactivate your own account.";
            return RedirectToAction(nameof(Index));
        }

        user.IsActive = false;

        var result = await _userManager.UpdateAsync(user);

        if (result.Succeeded)
        {
            await _userManager.UpdateSecurityStampAsync(user);
            TempData["Message"] = "User deactivated successfully.";
        }
        else
        {
            TempData["Message"] = "Could not deactivate the user.";
        }

        return RedirectToAction(nameof(Index));
    }
}