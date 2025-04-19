
using Kemet.BusinessLayer.Interfaces;
using Kemet.BusinessLayer.Models;
using Kemet.DataAccessLayer.Context;
using Kemet.DataAccessLayer.Repository;

namespace Kemet.BusinessLayer.Repository;
public class UnitofWork : IUnitofWork
{
    private KemetContext _context;

    public UnitofWork(KemetContext context)
    {
        _context = context;
        Users = new Repository<ApplicationUser>(_context);
        Bookings = new BookingRepository(_context);
        Chats = new Repository<Chat>(_context);
        Messages = new Repository<Message>(_context);
        Payments = new Repository<Payment>(_context);
        Places = new Repository<Place>(_context);
        PlaceTrips = new Repository<PlaceTrip>(_context);
        Posts = new Repository<Post>(_context);
        Projects = new Repository<Project>(_context);
        Reactions = new Repository<Reaction>(_context);
        Replies = new Repository<Reply>(_context);
        Reviews = new Repository<Review>(_context);
        //Services = new Repository<Service>(_context);
        Services = new ServiceRepository(_context);
        UserLanguages = new Repository<UserLanguage>(_context);
    }

    public IRepository<ApplicationUser> Users { get; }

    public IRepository<Booking> Bookings { get; }

    public IRepository<Chat> Chats { get; }

    public IRepository<Message> Messages { get; }

    public IRepository<Payment> Payments { get; }

    public IRepository<Place> Places { get; }

    public IRepository<PlaceTrip> PlaceTrips { get; }

    public IRepository<Post> Posts { get; }

    public IRepository<Project> Projects { get; }

    public IRepository<Reaction> Reactions { get; }

    public IRepository<Reply> Replies { get; }

    public IRepository<Review> Reviews { get; }

    //public IRepository<Service> Services { get; }
    public IServiceRepository Services {  get; }

    public IRepository<UserLanguage> UserLanguages { get; }

    public IBookingRepository BookingRepository { get; }



    public void Dispose()
    {
        _context.Dispose();
    }

    public async Task<int> SaveAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
