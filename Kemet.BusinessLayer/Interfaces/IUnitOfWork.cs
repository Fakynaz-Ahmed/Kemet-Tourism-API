using Kemet.BusinessLayer.Models;


namespace Kemet.BusinessLayer.Interfaces;

public interface IUnitofWork : IDisposable
{
    IRepository<ApplicationUser> Users { get; }
    IBookingRepository Bookings { get; }
    IChatRepository Chats { get; }
    IRepository<Message> Messages { get; }
    IRepository<Place> Places { get; }
    IRepository<Place> PlaceTrips { get; }
    IPostRepository Posts { get; }
    IRepository<Reply> Replies { get; }
    IProjectRepository Projects { get; }
    IReviewRepository Reviews { get; }
    IServiceRepository Services { get; }
    IPaymentRepository Payments { get; }
    IRepository<UserLanguage> UserLanguages { get; }
    Task<int> SaveAsync();
}
