using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UTB.Casino.Application.Abstraction;
using UTB.Casino.Domain.Entities;

namespace UTB.Casino.Web.Areas.Admin.Controllers;

[Area("Admin"), Authorize(Roles = "Admin")]
public class AccountController : Controller
{
    private readonly IAdminDataService _s;

    public AccountController(IAdminDataService s) => _s = s;

    public IActionResult Index() => View(_s.Accounts());

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var x = _s.Account(id);

        return x == null ? NotFound() : View(x);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Edit(Account x)
    {
        if (!ModelState.IsValid)
        {
            return View(x);
        }

        return _s.Save(x)
            ? RedirectToAction(nameof(Index))
            : NotFound();
    }
}