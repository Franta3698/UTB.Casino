using UTB.Casino.Application.ViewModels;

namespace UTB.Casino.Application.Abstraction;

public interface IAdminUserService
{
    Task<IList<AdminUserViewModel>> GetAllAsync();

    Task<AdminUserViewModel?> GetAsync(int id);

    Task<bool> SaveAsync(AdminUserViewModel model);

    Task<bool> DeleteAsync(int id);
}