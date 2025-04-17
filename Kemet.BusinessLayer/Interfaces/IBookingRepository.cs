using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kemet.BusinessLayer.Models;

namespace Kemet.BusinessLayer.Interfaces
{
    public interface IBookingRepository : IRepository<Booking>
    {
        Task<IEnumerable<Booking>> GetAllWithServiceAndTouristAsync();
        Task<IEnumerable<Booking>> GetBookingsForUserAsync(string userId);
        Task<Booking> GetWithDetailsByIdAsync(int id);
    }
}
