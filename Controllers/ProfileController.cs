using ECLIP.Models;
using ECLIP.Services.Interfaces;
using ECLIP.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ECLIP.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        
       
            private readonly IProfileService _profileService;
            private readonly UserManager<ApplicationUser> _userManager;

            public ProfileController(
                IProfileService profileService,
                UserManager<ApplicationUser> userManager)
            {
                _profileService = profileService;
                _userManager = userManager;
            }

            private string UserId => _userManager.GetUserId(User)!;

            [HttpGet]
            public async Task<IActionResult> Index()
            {
                var profile = await _profileService.GetProfileAsync(UserId);

                if (profile == null)
                    return RedirectToAction(nameof(Create));

                return View(profile);
            }

            [HttpGet]
            public IActionResult Create()
            {
                return View(new ProfileVM());
            }

            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Create(ProfileVM model)
            {
                if (!ModelState.IsValid)
                    return View(model);

                var success = await _profileService.CreateProfileAsync(UserId, model);

                if (!success)
                    return RedirectToAction(nameof(Index));

                return RedirectToAction(nameof(Index));
            }

            [HttpGet]
            public async Task<IActionResult> Edit()
            {
                var profile = await _profileService.GetProfileAsync(UserId);

                if (profile == null)
                    return NotFound();

                return View(profile);
            }

            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Edit(ProfileVM model)
            {
                if (!ModelState.IsValid)
                    return View(model);

                var success = await _profileService.UpdateProfileAsync(UserId, model);

                if (!success)
                    return NotFound();

                return RedirectToAction(nameof(Index));
            }

            [HttpGet]
            public async Task<IActionResult> Delete()
            {
                var profile = await _profileService.GetProfileAsync(UserId);

                if (profile == null)
                    return NotFound();

                return View(profile);
            }

            [HttpPost, ActionName("Delete")]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> DeleteConfirmed()
            {
                await _profileService.DeleteProfileAsync(UserId);

                return RedirectToAction(nameof(Create));
            }
        }
    }
