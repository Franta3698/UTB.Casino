<<<<<<< HEAD
using System.Globalization;
=======
﻿using System.Globalization;
>>>>>>> 0ceb6d8aef38cbfa368dc46f2dcd2d47c9b217aa
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UTB.Casino.Application.Abstraction;
using UTB.Casino.Application.ViewModels;
<<<<<<< HEAD
using UTB.Casino.Domain.Entities;
=======
>>>>>>> 0ceb6d8aef38cbfa368dc46f2dcd2d47c9b217aa

namespace UTB.Casino.Web.Controllers;

[Authorize(Roles = "Player,Admin")]
public class GameController : Controller
{
    private readonly IGameAppService _games;
    private readonly IAccountAppService _accounts;
    private readonly IGameSessionAppService _sessions;

    public GameController(
        IGameAppService games,
        IAccountAppService accounts,
        IGameSessionAppService sessions)
    {
        _games = games;
        _accounts = accounts;
        _sessions = sessions;
    }

    public IActionResult Index()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var account = _accounts.GetByUserId(userId);

<<<<<<< HEAD
        if (account == null)
        {
            return NotFound();
        }

        var model = new GameLobbyViewModel
        {
            Balance = account.Balance,
            Currency = account.Currency,
            Games = _games.SelectAll()
                .Select(game => new GameLobbyGameViewModel
                {
                    Game = game
                })
                .ToList()
        };

        return View(model);
=======
        ViewBag.Balance = account?.Balance ?? 0m;

        return View(_games.SelectAll());
>>>>>>> 0ceb6d8aef38cbfa368dc46f2dcd2d47c9b217aa
    }

    [HttpGet]
    public IActionResult Play(int id)
    {
        var game = _games.GetById(id);

        if (game == null || !game.IsActive)
        {
            return NotFound();
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var defaultChoice = id switch
        {
            1 => "red",
            2 => "any",
            3 => "7",
            _ => string.Empty
        };

        var model = new PlayViewModel
        {
            GameId = id,
            Bet = Math.Max(1m, game.Cost),
            Choice = defaultChoice
        };

        // Nastavení je uloženo v session konkrétního přihlášeného uživatele.
        var betValue = HttpContext.Session.GetString(GetSessionKey(userId, id, "Bet"));
        if (decimal.TryParse(betValue, NumberStyles.Number, CultureInfo.InvariantCulture, out var savedBet))
        {
            model.Bet = Math.Max(game.Cost, savedBet);
        }

        var savedChoice = HttpContext.Session.GetString(GetSessionKey(userId, id, "Choice"));
        if (!string.IsNullOrWhiteSpace(savedChoice))
        {
            model.Choice = savedChoice;
        }

        var savedNumber = HttpContext.Session.GetString(GetSessionKey(userId, id, "RouletteNumber"));
        if (int.TryParse(savedNumber, out var rouletteNumber))
        {
            model.RouletteNumber = rouletteNumber;
        }

<<<<<<< HEAD
        var account = _accounts.GetByUserId(
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!));

        if (account != null &&
            TempData.TryGetValue("LastPlayedSessionId", out var sessionIdValue) &&
            int.TryParse(sessionIdValue?.ToString(), out var sessionId))
        {
            var lastSession = _sessions.GetById(sessionId);

            if (lastSession != null &&
                lastSession.AccountId == account.Id &&
                lastSession.GameId == id &&
                lastSession.EndTime != null)
            {
                model.LastSession = lastSession;
            }
        }

=======
>>>>>>> 0ceb6d8aef38cbfa368dc46f2dcd2d47c9b217aa
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Play(PlayViewModel model)
    {
        var game = _games.GetById(model.GameId);

        if (game == null || !game.IsActive)
        {
            return NotFound();
        }

        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        SaveGameSettings(userIdClaim, model);

        string selectedChoice;

        if (model.GameId == 1)
        {
            if (model.Choice == "number")
            {
                if (!model.RouletteNumber.HasValue ||
                    model.RouletteNumber.Value < 0 ||
                    model.RouletteNumber.Value > 36)
                {
                    ModelState.AddModelError(
                        nameof(model.RouletteNumber),
                        "Vyberte číslo v rozsahu 0 až 36.");
                }

                selectedChoice = model.RouletteNumber?.ToString() ?? string.Empty;
            }
            else if (model.Choice == "red" || model.Choice == "black")
            {
                selectedChoice = model.Choice;
            }
            else
            {
                selectedChoice = string.Empty;
                ModelState.AddModelError(nameof(model.Choice), "Vyberte platnou možnost rulety.");
            }
        }
        else if (model.GameId == 2)
        {
            selectedChoice = "any";
        }
        else if (model.GameId == 3)
        {
            if (!int.TryParse(model.Choice, out var diceGuess) || diceGuess < 2 || diceGuess > 12)
            {
                ModelState.AddModelError(nameof(model.Choice), "Tip musí být v rozsahu 2 až 12.");
            }

            selectedChoice = model.Choice;
        }
        else
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var account = _accounts.GetByUserId(userId);

        if (account == null)
        {
            return NotFound();
        }

        if (model.Bet < game.Cost)
        {
            ModelState.AddModelError(
                nameof(model.Bet),
                $"Minimální sázka je {game.Cost:N2} Kč.");

            return View(model);
        }

<<<<<<< HEAD
        if (model.Bet > account.Balance)
        {
            ModelState.AddModelError(
                nameof(model.Bet),
                $"Na účtu máte pouze {account.Balance:N2} Kč. Sázka nemůže být vyšší než váš zůstatek.");

            return View(model);
        }

=======
>>>>>>> 0ceb6d8aef38cbfa368dc46f2dcd2d47c9b217aa
        var session = _sessions.Play(
            account.Id,
            game.Id,
            model.Bet,
            game.Name,
            selectedChoice);

        if (session == null)
        {
            ModelState.AddModelError(string.Empty, "Nedostatek prostředků nebo neplatná sázka.");
            return View(model);
        }

        var random = Random.Shared;
        decimal payout = 0m;
        string result;

        if (game.Id == 1)
        {
            var number = random.Next(0, 37);
            var redNumbers = new[]
            {
                1, 3, 5, 7, 9, 12, 14, 16, 18,
                19, 21, 23, 25, 27, 30, 32, 34, 36
            };

            var isRed = redNumbers.Contains(number);
            var color = number == 0 ? "green" : isRed ? "red" : "black";
            var numericPick = int.TryParse(selectedChoice, out var selectedNumber) && selectedNumber == number;
            var colorPick = selectedChoice == color;
            var won = numericPick || colorPick;

            payout = numericPick
                ? model.Bet * 36m
                : colorPick ? model.Bet * 2m : 0m;

            result = $"Ruleta: {number} ({color}). {(won ? "Výhra" : "Prohra")}";
        }
        else if (game.Id == 2)
        {
            var first = random.Next(1, 7);
            var second = random.Next(1, 7);
            var third = random.Next(1, 7);

            payout = first == second && second == third
                ? model.Bet * 10m
                : first == second || second == third || first == third
                    ? model.Bet * 2m
                    : 0m;

<<<<<<< HEAD
            result = $"Automaty: {first} | {second} | {third}. {(payout > 0 ? "Výhra" : "Prohra")}";
=======
            result = $"Automaty: {first} | {second} | {third}. Výplata: {payout:N2} Kč";
>>>>>>> 0ceb6d8aef38cbfa368dc46f2dcd2d47c9b217aa
        }
        else
        {
            var first = random.Next(1, 7);
            var second = random.Next(1, 7);
            var sum = first + second;
            var won = int.TryParse(selectedChoice, out var guess) && guess == sum;

            payout = won ? model.Bet * 5m : 0m;
            result = $"Kostky: {first} + {second} = {sum}. {(won ? "Výhra" : "Prohra")}";
        }

        var settlementSucceeded = _sessions.Settle(
            session.Id,
            payout,
            result);

        if (!settlementSucceeded)
        {
            TempData["GameError"] =
                "Hru se nepodařilo dokončit a výhru zaúčtovat. " +
                "Kontaktujte administrátora.";

<<<<<<< HEAD
            return RedirectToAction(nameof(Index));
        }

        TempData["LastPlayedSessionId"] = session.Id;

        return RedirectToAction(nameof(Play), new { id = model.GameId });
=======
            return RedirectToAction(nameof(History));
        }

        TempData["GameResult"] = $"{result} | Výplata: {payout:N2} Kč";

        return RedirectToAction(nameof(History));
>>>>>>> 0ceb6d8aef38cbfa368dc46f2dcd2d47c9b217aa
    }

    private void SaveGameSettings(string userId, PlayViewModel model)
    {
        var prefix = $"GameSettings:{userId}:{model.GameId}";

        HttpContext.Session.SetString(
            $"{prefix}:Bet",
            model.Bet.ToString(CultureInfo.InvariantCulture));

        if (model.GameId == 1 || model.GameId == 3)
        {
            HttpContext.Session.SetString($"{prefix}:Choice", model.Choice ?? string.Empty);
        }

        if (model.GameId == 1)
        {
            if (model.RouletteNumber.HasValue)
            {
                HttpContext.Session.SetString(
                    $"{prefix}:RouletteNumber",
                    model.RouletteNumber.Value.ToString(CultureInfo.InvariantCulture));
            }
            else
            {
                HttpContext.Session.Remove($"{prefix}:RouletteNumber");
            }
        }
    }

    private static string GetSessionKey(string userId, int gameId, string setting)
    {
        return $"GameSettings:{userId}:{gameId}:{setting}";
    }

    public IActionResult History()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var account = _accounts.GetByUserId(userId);

        return account == null
            ? NotFound()
            : View(_sessions.GetHistory(account.Id));
    }
}