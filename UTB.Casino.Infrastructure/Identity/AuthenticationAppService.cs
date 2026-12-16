<<<<<<< HEAD
﻿using Microsoft.AspNetCore.Identity;
=======
using Microsoft.AspNetCore.Identity;
>>>>>>> 0ceb6d8aef38cbfa368dc46f2dcd2d47c9b217aa
using Microsoft.EntityFrameworkCore;
using UTB.Casino.Application.Abstraction;
using UTB.Casino.Application.ViewModels;
using UTB.Casino.Domain.Entities;
using UTB.Casino.Infrastructure.Database;

namespace UTB.Casino.Infrastructure.Identity;

public class AuthenticationAppService : IAuthenticationAppService
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly CasinoDbContext _dbContext;

    public AuthenticationAppService(
        UserManager<User> userManager,
        SignInManager<User> signInManager,
        CasinoDbContext dbContext)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _dbContext = dbContext;
    }

    public async Task<(bool Success, IEnumerable<string> Errors)> RegisterAsync(
        RegisterViewModel model)
    {
        await using var transaction =
            await _dbContext.Database.BeginTransactionAsync();

        var user = new User
        {
            UserName = model.Username,
            Email = model.Email,
            FirstName = model.FirstName,
            LastName = model.LastName,
            PhoneNumber = model.Phone
        };

        // Vytvoření uživatele
        var createResult = await _userManager.CreateAsync(
            user,
            model.Password!);

        if (!createResult.Succeeded)
        {
            await transaction.RollbackAsync();

            return (
                false,
                createResult.Errors.Select(error => error.Description));
        }

        // Přiřazení role Player
        var roleResult = await _userManager.AddToRoleAsync(
            user,
            "Player");

        if (!roleResult.Succeeded)
        {
            await transaction.RollbackAsync();

            return (
                false,
                roleResult.Errors.Select(error => error.Description));
        }

        // Vytvoření herního účtu
        var account = new Account
        {
            UserId = user.Id,
            Balance = 1000m,
            Currency = "CZK"
        };

        _dbContext.Accounts.Add(account);

        await _dbContext.SaveChangesAsync();

        // Potvrzení registrace
        await transaction.CommitAsync();

        await _signInManager.SignInAsync(
            user,
            isPersistent: false);

        return (true, Array.Empty<string>());
    }

    public async Task<bool> LoginAsync(LoginViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Username) ||
            string.IsNullOrEmpty(model.Password))
        {
            return false;
        }

        var login = model.Username.Trim();
<<<<<<< HEAD

        // Nejprve hledáme podle uživatelského jména.
        // Normalizované hodnoty umožňují přihlášení bez ohledu na velikost písmen.
        var normalizedUsername = _userManager.NormalizeName(login);
        var user = await _dbContext.Users.FirstOrDefaultAsync(
            item => item.NormalizedUserName == normalizedUsername);

        // Pokud uživatelské jméno neexistuje, zkusíme e-mail.
        if (user == null)
        {
            var normalizedEmail = _userManager.NormalizeEmail(login);
            user = await _dbContext.Users.FirstOrDefaultAsync(
                item => item.NormalizedEmail == normalizedEmail);
=======
        var normalizedUsername = _userManager.NormalizeName(login);

        // Nejprve hledáme podle uživatelského jména.
        var user = await _userManager.FindByNameAsync(normalizedUsername);

        // Pokud nebyl nalezen, zkusíme e-mailovou adresu.
        if (user == null)
        {
            var normalizedEmail = _userManager.NormalizeEmail(login);
            user = await _userManager.FindByEmailAsync(normalizedEmail);
>>>>>>> 0ceb6d8aef38cbfa368dc46f2dcd2d47c9b217aa
        }

        if (user == null)
        {
            return false;
        }

        var result = await _signInManager.PasswordSignInAsync(
            user,
            model.Password,
            model.RememberMe,
            lockoutOnFailure: true);

        return result.Succeeded;
    }

    public Task LogoutAsync()
    {
        return _signInManager.SignOutAsync();
    }
}