using Kemet.BusinessLayer.Interfaces;
using Kemet.BusinessLayer.Models;
using Kemet.BusinessLayer.Repository;
using Kemet.DataAccessLayer.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kemet.DataAccessLayer.Repository
{
    public class ReviewRepository : Repository<Review>, IReviewRepository
    {
        public ReviewRepository(KemetContext context) : base(context)
        {
        }

        public IEnumerable<Review> GetAllReview()
        {
            return _context.Reviews.Include(r => r.Tourist)
                                   .Include(r=>r.Booking)
                                   .ThenInclude(b => b.Service)
                                   .ToList();
        }
        public Review? GetReviewById(int id)
        {
            return _context.Reviews.Find(id);
        }
        public void AddnewReview(Review newReview)
        {
            _context.Reviews.Add(newReview);
        }

        public void DeleteReview(Review review)
        {
            _context.Reviews.Remove(review);
        }

    }
}
