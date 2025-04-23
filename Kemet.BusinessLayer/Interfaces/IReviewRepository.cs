using Kemet.BusinessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kemet.BusinessLayer.Interfaces
{
    public interface IReviewRepository:IRepository<Review>
    {
        public IEnumerable<Review> GetAllReview();
        public void AddnewReview(Review newReview);
        public void DeleteReview(Review review);
        public Review? GetReviewById(int id);
    }
}
