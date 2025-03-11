using Kemet.BusinessLayer.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace Kemet.DataAccessLayer.Context
{
    public class KemetContext : IdentityDbContext<ApplicationUser>
    {
        public KemetContext(DbContextOptions<KemetContext> options) : base(options) {}
        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<UserLanguage>()
                .HasKey(ul => new { ul.UserId, ul.Language });
        }
    }
}
