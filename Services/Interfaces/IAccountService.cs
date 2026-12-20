using ECLIP.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace ECLIP.Services.Interfaces
{
    public interface IAccountService
    {
        Task<IdentityResult> RegisterAsync(RegisterVM model);

        Task<bool> LoginAsync(LoginVM model);

        Task LogoutAsync();
    }
}
