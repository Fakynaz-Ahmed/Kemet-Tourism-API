using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Kemet.BusinessLayer.Interfaces;
using Kemet.BusinessLayer.Models;
using Kemet.BusinessLayer.Repository;
using Kemet.DataAccessLayer.Context;
using Microsoft.EntityFrameworkCore;

namespace Kemet.DataAccessLayer.Repository
{
    public class PaymentRepository : Repository<Payment>, IPaymentRepository
    {
        private readonly KemetContext _context;
        public PaymentRepository(KemetContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Payment>> GetAllWithDetailsAsync()
        {
            return await _context.Payments
                .Include(p => p.Booking)
                .ThenInclude(b => b.Service)
                .Include(p => p.Tourist)
                .ToListAsync();
        }

        public async Task<IEnumerable<Payment>> GetPaymentsByProviderIdAsync(string providerId)
        {
            return await _context.Payments
                .Include(p => p.Tourist)
                .Include(p => p.Booking)
                .ThenInclude(b => b.Service)
                .Where(p => p.Booking.Service.ProviderId == providerId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Payment>> GetPaymentsByTouristIdAsync(string touristId)
        {
            return await _context.Payments
                .Include(p => p.Tourist)
                .Include(p => p.Booking)
                .ThenInclude(b => b.Service)
                .Where(p => p.TouristId == touristId)
                .ToListAsync();
        }
        public async Task<Payment> GetPaymentWithDetailsByIdAsync(int id)
        {
            return await _context.Payments
                .Include(p => p.Booking)
                .ThenInclude(b => b.Service)
                .Include(p => p.Tourist)
                .Include(p => p.Status)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}
