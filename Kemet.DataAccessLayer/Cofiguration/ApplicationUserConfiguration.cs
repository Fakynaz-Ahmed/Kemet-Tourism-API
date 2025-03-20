
using Kemet.BusinessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kemet.DataAccessLayer.Cofiguration
{
    public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.HasMany(u=>u.Payments).WithOne(r => r.Tourist).HasForeignKey(r => r.TouristId).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
