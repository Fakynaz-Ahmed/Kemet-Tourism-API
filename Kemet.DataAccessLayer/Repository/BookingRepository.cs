using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kemet.BusinessLayer.Interfaces;
using Kemet.BusinessLayer.Models;
using Kemet.BusinessLayer.Repository;
using Kemet.DataAccessLayer.Context;
using Microsoft.EntityFrameworkCore;

namespace Kemet.DataAccessLayer.Repository
{
    public class BookingRepository : Repository<Booking>, IBookingRepository
    {
        private readonly KemetContext _context;
        public BookingRepository(KemetContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Booking>> GetAllAsync()
        {
            return await _context.Bookings.Include(b=>b.Service).Include(b=>b.Tourist).ToListAsync();
        }
        public async Task<Booking> GetByIdAsync(int id)
        {
            return await _context.Bookings.FindAsync(id);
        }
        public async Task AddAsync(Booking entity)
        {
            await _context.Bookings.AddAsync(entity);
        }
        public void Update(Booking entity)
        {
            _context.Bookings.Update(entity);
        }
        public void Delete(Booking entity)
        {
            _context.Bookings.Remove(entity);
        }
        public async Task<IEnumerable<Booking>> GetAllWithServiceAndTouristAsync()
        {
            return await _context.Bookings.Include(b=>b.Service).Include(b=>b.Tourist).ToListAsync();
        }

        public async Task<Booking> GetWithDetailsByIdAsync(int id)
        {
            return await _context.Bookings.Include(b=>b.Service).Include(b=>b.Tourist).FirstOrDefaultAsync(b=>b.Id == id);
        }

        public async Task<IEnumerable<Booking>> GetBookingsForUserAsync(string? userId)
        {
            return await _context.Bookings.Include(b=>b.Service).Include(b=>b.Tourist).Where(b=>b.TouristId == userId)?.ToListAsync();
        }
    }
}
