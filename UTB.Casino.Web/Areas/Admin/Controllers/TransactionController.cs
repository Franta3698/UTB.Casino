using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UTB.Casino.Application.Abstraction;
using UTB.Casino.Domain.Entities;

namespace UTB.Casino.Web.Areas.Admin.Controllers;

[Area("Admin"), Authorize(Roles = "Admin")]
public class TransactionController : Controller
{
    private readonly IAdminDataService _s;

    public TransactionController(IAdminDataService s) => _s = s;

    public IActionResult Index() => View(_s.Transactions());

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var x = _s.Transaction(id);

        return x == null ? NotFound() : View(x);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Edit(Transaction x)
    {
        ModelState.Remove(nameof(Transaction.Account));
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
        _s.DeleteTransaction(id)
            ? RedirectToAction(nameof(Index))
            : NotFound();
}