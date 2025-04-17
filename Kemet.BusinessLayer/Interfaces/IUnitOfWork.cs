using Kemet.BusinessLayer.Models;


namespace Kemet.BusinessLayer.Interfaces;

public interface IUnitOfWork : IDisposable
{
    //IRepository<Message> Messages { get; }
    //IRepository<Replay> Replies { get; }
    //IRepository<Settings> Settings{ get; }
    //IRepository<Notification> Notifications { get; }
    IBookingRepository BookingRepository { get; }
    Task<int> SaveChangesAsync();


    public interface IUnitofWork : IDisposable
    {
        IRepository<ApplicationUser> Users { get; }
        IRepository<Booking> Bookings { get; }
        IRepository<Chat> Chats { get; }
        IRepository<Message> Messages { get; }
        IRepository<Payment> Payments { get; }
        IRepository<Place> Places { get; }
        IRepository<PlaceTrip> PlaceTrips { get; }
        IRepository<Post> Posts { get; }
        IRepository<Project> Projects { get; }
        IRepository<Reaction> Reactions { get; }
        IRepository<Reply> Replies { get; }
        IRepository<Review> Reviews { get; }
        IRepository<Service> Services { get; }
        IRepository<UserLanguage> UserLanguages { get; }
        Task<int> SaveAsync();
    }
}