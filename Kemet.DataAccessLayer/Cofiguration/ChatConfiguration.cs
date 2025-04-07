
using Kemet.BusinessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kemet.DataAccessLayer.Cofiguration
{
    public class ChatConfiguration : IEntityTypeConfiguration<Chat>
    {
        public void Configure(EntityTypeBuilder<Chat> builder)
        {
            builder.HasOne(c=>c.Sender).WithMany(u => u.SenderChats).HasForeignKey(u=>u.SenderId).OnDelete(DeleteBehavior.NoAction);
            builder.HasOne(c=>c.Receiver).WithMany(u => u.ReceiverChats).HasForeignKey(u=>u.ReceiverId).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
