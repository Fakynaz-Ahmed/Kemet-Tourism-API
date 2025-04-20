using Kemet.BusinessLayer.BusinessServices;
using Kemet.BusinessLayer.DTOs;
using Kemet.BusinessLayer.Interfaces;
using Kemet.BusinessLayer.Models;
using Kemet.BusinessLayer.Repository;
using Kemet.DataAccessLayer.Context;
using Microsoft.EntityFrameworkCore;

namespace Kemet.DataAccessLayer.Repository
{
    public class PostRepository : Repository<Post>, IPostRepository
    {
        public PostRepository(KemetContext context) : base(context)
        {
        }

        public async Task<IEnumerable<PostDTO>> GetPosts(int skip, int take, int filterType)
        {
            var query = _context.Posts.AsQueryable();
            query = query.Include(w => w.User).Include(w => w.Replies);
            switch (filterType)
            {
                case 1:
                    query = query.OrderByDescending(w => w.Replies.Count);
                    break;
                default:
                    query = query.OrderByDescending(w => w.PostDate);
                    break;
            }
            var result = query
                .Select(w => new PostDTO
                {
                    Author = $"{w.User.FirstName} {w.User.LastName}",
                    TimeAgo = DataAndTimeService.GetTimeAgo(w.PostDate),
                    PostTitle = w.Title,
                    NumberOfComments = w.Replies.Count
                });
            return await result.Skip(skip).Take(take).ToListAsync();
        }

        public Task<Post> GetPostWithReplies(int postId)
        {
            return _context.Posts.Include(p => p.User)
                                .Include(p => p.Replies)
                                .ThenInclude(p => p.User)
                                .FirstOrDefaultAsync(p => p.Id == postId);
        }
    }
}
