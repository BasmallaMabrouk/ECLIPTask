using ECLIP.ViewModels;

namespace ECLIP.Services.Interfaces
{
    public interface IProfileService
    {
        Task<ProfileVM?> GetProfileAsync(string userId);

        Task<bool> CreateProfileAsync(
            string userId,
            ProfileVM model);

        Task<bool> UpdateProfileAsync(
            string userId,
            ProfileVM model);

        Task<bool> DeleteProfileAsync(
            string userId);
    }
}
