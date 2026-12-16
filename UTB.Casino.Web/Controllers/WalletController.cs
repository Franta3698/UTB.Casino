using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UTB.Casino.Application.Abstraction;
using UTB.Casino.Application.ViewModels;

namespace UTB.Casino.Web.Controllers;

[Authorize]
public class WalletController : Controller
{
    private readonly IAccountAppService _accounts;

    public WalletController(IAccountAppService accounts)
    {
        _accounts = accounts;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userId, out int id))
        {
            return Unauthorized();
        }

        var account = _accounts.GetByUserId(id);

        if (account == null)
        {
            return NotFound("Účet nebyl nalezen.");
        }

        var model = new WalletViewModel
        {
            Balance = account.Balance,
            AvailableBonuses = _accounts.GetAvailableBonuses(id).ToList()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult RedeemBonus(int bonusId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userId, out int id))
        {
            return Unauthorized();
        }

        if (bonusId <= 0)
        {
            TempData["BonusError"] = "Neplatný bonus.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            if (_accounts.RedeemBonus(bonusId, id))
            {
                TempData["BonusSuccess"] = "Bonus byl úspěšně vyzvednut a kredity byly připsány na účet.";
            }
            else
            {
                TempData["BonusError"] = "Bonus nelze vyzvednout. Mohl již být použit, vypršela jeho platnost nebo vám nepatří.";
            }
        }
        catch
        {
            TempData["BonusError"] = "Vyzvednutí bonusu se nezdařilo. Zkuste to prosím znovu.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UpdateBalance(decimal value)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userId, out int id))
        {
            return Unauthorized();
        }

        if (!ModelState.IsValid || value < 0)
        {
            return BadRequest("Neplatná hodnota.");
        }

        var account = _accounts.GetByUserId(id);

        if (account == null)
        {
            return NotFound("Účet nebyl nalezen.");
        }

        var difference = value - account.Balance;

        if (difference > 0)
        {
            if (!_accounts.Deposit(account.Id, difference))
            {
                return BadRequest("Vklad se nezdařil.");
            }
        }
        else if (difference < 0)
        {
            if (!_accounts.Withdraw(account.Id, Math.Abs(difference)))
            {
                return BadRequest("Výběr se nezdařil.");
            }
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Withdraw(decimal amount)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userId, out int id))
        {
            return Unauthorized();
        }

        if (!ModelState.IsValid || amount <= 0)
        {
            return BadRequest("Neplatná částka.");
        }

        var account = _accounts.GetByUserId(id);

        if (account == null)
        {
            return NotFound("Účet nebyl nalezen.");
        }

        if (!_accounts.Withdraw(account.Id, amount))
        {
            return BadRequest("Výběr se nezdařil (nedostatek prostředků nebo chyba uložení).");
        }

        return RedirectToAction(nameof(Index));
    }
}
