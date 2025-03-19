
using Kemet.BusinessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kemet.DataAccessLayer.Cofiguration
{
    public class ServiceConfiguration : IEntityTypeConfiguration<Service>
    {
        public void Configure(EntityTypeBuilder<Service> builder)
        {
            builder
                .HasOne(s => s.ApprovedBy)
                .WithMany(s => s.ApprovedServices)
                .HasForeignKey(w => w.ApprovedById)
                .OnDelete(DeleteBehavior.NoAction);
            
            builder
                .HasOne(s => s.Provider)
                .WithMany(s => s.ProvidedServices)
                .HasForeignKey(w => w.ProviderId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
