using Kemet.BusinessLayer.Models;

namespace Kemet.BusinessLayer.Interfaces
{
    public interface IUnitOfWork: IDisposable
    {
        //IRepository<Message> Messages { get; }
        //IRepository<Replay> Replies { get; }
        //IRepository<Settings> Settings{ get; }
        //IRepository<Notification> Notifications { get; }
        Task<int> SaveChangesAsync();

    }
}
