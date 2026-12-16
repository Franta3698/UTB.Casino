using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UTB.Casino.Application.Abstraction;
using UTB.Casino.Application.ViewModels;

namespace UTB.Casino.Infrastructure.Identity;

public class AdminUserService : IAdminUserService
{
    private readonly UserManager<User> _userManager;

    public AdminUserService(UserManager<User> userManager)
    {
        _userManager = userManager;
    }

    // Vrátí všechny uživatele
    public async Task<IList<AdminUserViewModel>> GetAllAsync()
    {
        var users = await _userManager.Users
            .OrderBy(user => user.Id)
            .ToListAsync();

        var result = new List<AdminUserViewModel>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);

            var role = roles.FirstOrDefault() ?? "Player";

            result.Add(MapUser(user, role));
        }

        return result;
    }

    // Vrátí jednoho uživatele podle ID
    public async Task<AdminUserViewModel?> GetAsync(int id)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());

        if (user == null)
        {
            return null;
        }

        var roles = await _userManager.GetRolesAsync(user);

        var role = roles.FirstOrDefault() ?? "Player";

        return MapUser(user, role);
    }

    // Uloží změny uživatele
    public async Task<bool> SaveAsync(AdminUserViewModel model)
    {
        if (model.Role != "Admin" && model.Role != "Player")
        {
            return false;
        }

        var user = await _userManager.FindByIdAsync(
            model.Id.ToString());

        if (user == null)
        {
            return false;
        }

        // Poslední administrátor nesmí přijít o roli Admin.
        var currentRoles = await _userManager.GetRolesAsync(user);
        var isAdmin = currentRoles.Contains("Admin");

        if (isAdmin && model.Role != "Admin")
        {
            var administrators =
                await _userManager.GetUsersInRoleAsync("Admin");

            if (administrators.Count <= 1)
            {
                return false;
            }
        }

        // Aktualizace osobních údajů
        user.UserName = model.UserName;
        user.Email = model.Email;
        user.FirstName = model.FirstName;
        user.LastName = model.LastName;
        user.PhoneNumber = model.PhoneNumber;

        var updateResult = await _userManager.UpdateAsync(user);

        if (!updateResult.Succeeded)
        {
            return false;
        }

        if (currentRoles.Contains(model.Role))
        {
            return true;
        }

        // Nejdříve přidáme novou roli
        var addResult = await _userManager.AddToRoleAsync(
            user,
            model.Role);

        if (!addResult.Succeeded)
        {
            return false;
        }

        // Potom odebereme původní role
        var oldRoles = currentRoles
            .Where(role => role != model.Role)
            .ToList();

        if (oldRoles.Count > 0)
        {
            var removeResult = await _userManager.RemoveFromRolesAsync(
                user,
                oldRoles);

            if (!removeResult.Succeeded)
            {
                // Pokus o návrat k původnímu stavu
                await _userManager.RemoveFromRoleAsync(
                    user,
                    model.Role);

                return false;
            }
        }

        return true;
    }

    // Smaže uživatele
    public async Task<bool> DeleteAsync(int id)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());

        if (user == null)
        {
            return false;
        }

        // Ochrana posledního administrátora
        if (await _userManager.IsInRoleAsync(user, "Admin"))
        {
            var administrators =
                await _userManager.GetUsersInRoleAsync("Admin");

            if (administrators.Count <= 1)
            {
                return false;
            }
        }

        var result = await _userManager.DeleteAsync(user);

        return result.Succeeded;
    }

    // Převod Identity uživatele na ViewModel
    private static AdminUserViewModel MapUser(
        User user,
        string role)
    {
        return new AdminUserViewModel
        {
            Id = user.Id,
            UserName = user.UserName ?? string.Empty,
            Email = user.Email ?? string.Empty,
            FirstName = user.FirstName,
            LastName = user.LastName,
            PhoneNumber = user.PhoneNumber,
            Role = role
        };
    }
}