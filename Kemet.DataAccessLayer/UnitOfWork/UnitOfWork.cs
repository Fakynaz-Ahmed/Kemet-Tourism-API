using Kemet.BusinessLayer.Interfaces;
using Kemet.DataAccessLayer.Context;
using Kemet.DataAccessLayer.Repository;

namespace Kemet.DataAccessLayer.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly KemetContext _context;

        public UnitOfWork(KemetContext context)
        {
            this._context = context;
            BookingRepository= new BookingRepository(_context);
        }

        public IBookingRepository BookingRepository { get; }
        public void Dispose()
        {
            _context.Dispose();
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
