using Kemet.BusinessLayer.DTOs;
using Kemet.BusinessLayer.Models;

namespace Kemet.BusinessLayer.Interfaces
{
    public interface IPostRepository : IRepository<Post>
    {
        Task<IEnumerable<PostDTO>> GetPosts(int skip, int take, int filterType);

        Task<Post> GetPostWithReplies(int postId);
    }
}
