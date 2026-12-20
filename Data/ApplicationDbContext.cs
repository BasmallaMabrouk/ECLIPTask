using ECLIP.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ECLIP.Data
{
   
        public class ApplicationDbContext: IdentityDbContext<ApplicationUser>
        {
            public ApplicationDbContext(
                DbContextOptions<ApplicationDbContext> options)
                : base(options)
            {
            }
        public DbSet<UserProfile> UserProfiles { get; set; }
    }
    }
