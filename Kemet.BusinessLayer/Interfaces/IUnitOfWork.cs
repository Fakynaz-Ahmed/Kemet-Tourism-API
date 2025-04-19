using Kemet.BusinessLayer.Models;


namespace Kemet.BusinessLayer.Interfaces;

public interface IUnitofWork : IDisposable
{
    IRepository<ApplicationUser> Users { get; }
    IBookingRepository Bookings { get; }
    IRepository<Chat> Chats { get; }
    IRepository<Message> Messages { get; }
    IRepository<Payment> Payments { get; }
    IRepository<Place> Places { get; }
    IRepository<PlaceTrip> PlaceTrips { get; }
    IPostRepository Posts { get; }
    IRepository<Reply> Replies { get; }
    IRepository<Project> Projects { get; }
    IRepository<Review> Reviews { get; }
    public IServiceRepository Services { get; }

    IRepository<UserLanguage> UserLanguages { get; }
    Task<int> SaveAsync();
}
