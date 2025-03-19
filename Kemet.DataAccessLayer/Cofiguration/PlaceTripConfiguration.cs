
using Kemet.BusinessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kemet.DataAccessLayer.Cofiguration
{
    public class PlaceTripConfiguration : IEntityTypeConfiguration<PlaceTrip>
    {
        public void Configure(EntityTypeBuilder<PlaceTrip> builder)
        {
            builder.HasKey(w => new { w.PlaceId, w.ServiceId });

            //builder.HasOne(w => w.Place)
            //    .WithMany()
            //    .HasForeignKey(w => w.PlaceId);

            //builder.HasOne(w => w.Service)
            //    .WithMany()
            //    .HasForeignKey(w => w.ServiceId);
        }
    }
}
