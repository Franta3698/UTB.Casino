using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UTB.Casino.Application.Abstraction;
using UTB.Casino.Domain.Entities;

namespace UTB.Casino.Web.Areas.Admin.Controllers;

[Area("Admin"), Authorize(Roles = "Admin")]
public class BonusController : Controller
{
    private readonly IAdminDataService _s;

    public BonusController(IAdminDataService s) => _s = s;

    public IActionResult Index() => View(_s.Bonuses());

    [HttpGet]
    public IActionResult Create() => View(new Bonus { ValidUntil = DateTime.UtcNow.Date.AddDays(30) });

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create(Bonus x)
    {
        if (_s.Account(x.AccountId) == null)
            ModelState.AddModelError(nameof(x.AccountId), "Zadaný účet neexistuje.");

        if (!ModelState.IsValid) return View(x);
        if (!_s.Save(x))
        {
            ModelState.AddModelError(nameof(x.AccountId), "Bonus se nepodařilo uložit. Zkontrolujte zadaný účet.");
            return View(x);
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var x = _s.Bonus(id);
        return x == null ? NotFound() : View(x);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Edit(Bonus x)
    {
        if (_s.Account(x.AccountId) == null)
            ModelState.AddModelError(nameof(x.AccountId), "Zadaný účet neexistuje.");

        if (!ModelState.IsValid) return View(x);
        if (!_s.Save(x)) return NotFound();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Delete(int id) => _s.DeleteBonus(id) ? RedirectToAction(nameof(Index)) : NotFound();
}
