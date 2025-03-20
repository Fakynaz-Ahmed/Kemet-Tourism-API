using Kemet.BusinessLayer.Models;
using Kemet.DataAccessLayer.Cofiguration;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Kemet.DataAccessLayer.Context
{
    public class KemetContext : IdentityDbContext<ApplicationUser>
    {
        //public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Chat> Chats { get; set; }
        public DbSet<Ticket> CustomerSupportInquiries { get; set; }
        public DbSet<Inquiry> Inquiries { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Place> Places { get; set; }
        public DbSet<PlaceTrip> PlaceTrips { get; set; }
        public DbSet<Post> Posts { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<Reaction> Reactions { get; set; }
        public DbSet<Reply> Replies { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<UserLanguage> UserLanguages { get; set; }

        public KemetContext(DbContextOptions<KemetContext> options) : base(options) {}
        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<UserLanguage>()
                .HasKey(ul => new { ul.UserId, ul.Language });
            builder.Entity<Reply>().HasOne(r => r.User).WithMany().HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.NoAction);
            builder.ApplyConfiguration<PlaceTrip>(new PlaceTripConfiguration());
            builder.ApplyConfiguration<Service>(new ServiceConfiguration());
            builder.ApplyConfiguration<Post>(new PostConfiguration());
            builder.ApplyConfiguration<Chat>(new ChatConfiguration());
            builder.ApplyConfiguration<ApplicationUser>(new ApplicationUserConfiguration());

            base.OnModelCreating(builder);
        }
    }
}
