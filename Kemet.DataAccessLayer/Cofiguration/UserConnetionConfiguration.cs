
using Kemet.BusinessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kemet.DataAccessLayer.Cofiguration
{
    public class UserConnetionConfiguration : IEntityTypeConfiguration<UserConnetion>
    {
        public void Configure(EntityTypeBuilder<UserConnetion> builder)
        {
            builder.HasKey(u => u.UserId); 

            builder.HasOne(u => u.User)
                   .WithOne(u => u.UserConnetion)
                   .HasForeignKey<UserConnetion>(u => u.UserId);
        }
    }
}
