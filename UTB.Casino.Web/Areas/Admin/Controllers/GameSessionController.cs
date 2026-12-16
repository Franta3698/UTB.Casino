using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UTB.Casino.Application.Abstraction;
using UTB.Casino.Domain.Entities;

namespace UTB.Casino.Web.Areas.Admin.Controllers;

[Area("Admin"), Authorize(Roles = "Admin")]
public class GameSessionController : Controller
{
    private readonly IAdminDataService _s;

    public GameSessionController(IAdminDataService s) => _s = s;

    public IActionResult Index() => View(_s.Sessions());

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var x = _s.Session(id);

        return x == null ? NotFound() : View(x);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Edit(GameSession x)
    {
        ModelState.Remove(nameof(GameSession.Game));
        ModelState.Remove(nameof(GameSession.Account));
        if (!ModelState.IsValid)
        {
            return View(x);
        }

        return _s.Save(x)
            ? RedirectToAction(nameof(Index))
            : NotFound();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Delete(int id) =>
        _s.DeleteSession(id)
            ? RedirectToAction(nameof(Index))
            : NotFound();
}