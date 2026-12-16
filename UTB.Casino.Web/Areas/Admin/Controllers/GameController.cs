using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UTB.Casino.Application.Abstraction;
using UTB.Casino.Domain.Entities;

namespace UTB.Casino.Web.Areas.Admin.Controllers;

[Area("Admin"), Authorize(Roles = "Admin")]
public class GameController : Controller
{
    private readonly IGameAppService _games;

    public GameController(IGameAppService games) => _games = games;

    public IActionResult Index() => View(_games.SelectAll(true));

    [HttpGet]
    public IActionResult Create() => View(new Game());

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create(Game game)
    {
        if (!ModelState.IsValid)
        {
            return View(game);
        }

        _games.Create(game);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var game = _games.GetById(id);

        return game == null ? NotFound() : View(game);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Game game)
    {
        if (id != game.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(game);
        }

        if (!_games.Edit(game))
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult ToggleActive(int id)
    {
        return _games.ToggleActive(id)
            ? RedirectToAction(nameof(Index))
            : NotFound();
    }
}