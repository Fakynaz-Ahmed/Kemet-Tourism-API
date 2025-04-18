
using Kemet.BusinessLayer.Models;

namespace Kemet.BusinessLayer.Interfaces
{
    public interface IFilter
    {
        IQueryable<Post> ApplyFilter(IQueryable<Post> query);
    }
}
