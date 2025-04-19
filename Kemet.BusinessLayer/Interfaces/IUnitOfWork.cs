using Kemet.BusinessLayer.Models;


namespace Kemet.BusinessLayer.Interfaces;

public interface IUnitofWork : IDisposable
{
    IRepository<ApplicationUser> Users { get; }
    IBookingRepository BookingRepository { get; }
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
    //IRepository<Service> Services { get; }
    public IServiceRepository Services { get; }

    IRepository<UserLanguage> UserLanguages { get; }
    Task<int> SaveAsync();
}
