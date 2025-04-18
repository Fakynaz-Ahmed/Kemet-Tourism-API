using Kemet.BusinessLayer.Models;

namespace Kemet.BusinessLayer.Interfaces
{
    interface IPostRepository : IRepository<Post>
    {
        Task GetPosts(int skip, int take, string filter);
    }
}
