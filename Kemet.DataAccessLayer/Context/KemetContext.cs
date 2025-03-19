using Kemet.BusinessLayer.Models;
using Kemet.DataAccessLayer.Cofiguration;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Kemet.DataAccessLayer.Context
{
    public class KemetContext : IdentityDbContext<ApplicationUser>
    {
        public KemetContext(DbContextOptions<KemetContext> options) : base(options) {}
        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<UserLanguage>()
                .HasKey(ul => new { ul.UserId, ul.Language });

            builder.ApplyConfiguration<PlaceTrip>(new PlaceTripConfiguration());
            builder.ApplyConfiguration<Service>(new ServiceConfiguration());
        }
    }
}
