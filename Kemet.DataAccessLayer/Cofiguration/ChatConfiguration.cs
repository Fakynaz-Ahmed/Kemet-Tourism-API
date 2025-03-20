
using Kemet.BusinessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kemet.DataAccessLayer.Cofiguration
{
    public class ChatConfiguration : IEntityTypeConfiguration<Chat>
    {
        public void Configure(EntityTypeBuilder<Chat> builder)
        {
            builder.HasOne(c=>c.Tourist).WithMany(u => u.TouristChats).HasForeignKey(u=>u.TouristId).OnDelete(DeleteBehavior.NoAction);
            builder.HasOne(c=>c.User).WithMany(u => u.UserChats).HasForeignKey(u=>u.UserId).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
