using ECLIP.Data;
using ECLIP.Models;
using ECLIP.Services.Interfaces;
using ECLIP.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ECLIP.Services.Implemetation
{
    public class ProfileService : IProfileService
    {
        private readonly ApplicationDbContext _context;

        public ProfileService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ProfileVM?> GetProfileAsync(string userId)
        {
            return await _context.UserProfiles
                .AsNoTracking()
                .Where(p => p.UserId == userId)
                .Select(p => new ProfileVM
                {
                    Id = p.Id,
                    FullName = p.FullName,
                    PhoneNumber = p.PhoneNumber,
                    Address = p.Address,
                    DateOfBirth = p.DateOfBirth
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> CreateProfileAsync(
            string userId,
            ProfileVM model)
        {
            var exists = await _context.UserProfiles
                .AnyAsync(p => p.UserId == userId);

            if (exists)
                return false;

            var profile = new UserProfile
            {
                UserId = userId,
                FullName = model.FullName,
                PhoneNumber = model.PhoneNumber,
                Address = model.Address,
                DateOfBirth = model.DateOfBirth
            };

            _context.UserProfiles.Add(profile);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> UpdateProfileAsync(
            string userId,
            ProfileVM model)
        {
            var profile = await _context.UserProfiles
                .FirstOrDefaultAsync(p =>
                    p.Id == model.Id &&
                    p.UserId == userId);

            if (profile == null)
                return false;

            profile.FullName = model.FullName;
            profile.PhoneNumber = model.PhoneNumber;
            profile.Address = model.Address;
            profile.DateOfBirth = model.DateOfBirth;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteProfileAsync(string userId)
        {
            var profile = await _context.UserProfiles
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (profile == null)
                return false;

            _context.UserProfiles.Remove(profile);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
