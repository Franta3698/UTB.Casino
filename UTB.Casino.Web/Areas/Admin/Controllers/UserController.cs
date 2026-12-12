using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UTB.Casino.Application.Abstraction;
using UTB.Casino.Application.ViewModels;

namespace UTB.Casino.Web.Areas.Admin.Controllers;

[Area("Admin"), Authorize(Roles = "Admin")]
public class UserController : Controller
{
    private readonly IAdminUserService _s;

    public UserController(IAdminUserService s)
    {
        _s = s;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _s.GetAllAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var x = await _s.GetAsync(id);

        return x == null ? NotFound() : View(x);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(AdminUserViewModel x)
    {
        if (!ModelState.IsValid)
        {
            return View(x);
        }

        return await _s.SaveAsync(x)
            ? RedirectToAction(nameof(Index))
            : BadRequest("Uživatele se nepodařilo uložit.");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (int.TryParse(
                User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value,
                out var current) && current == id)
        {
            return BadRequest("Nelze odstranit vlastní účet.");
        }

        return await _s.DeleteAsync(id)
            ? RedirectToAction(nameof(Index))
            : NotFound();
    }
}