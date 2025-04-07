using Kemet.BusinessLayer.Interfaces;
using Kemet.DataAccessLayer.Context;

namespace Kemet.DataAccessLayer.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly KemetContext _context;

        public UnitOfWork(KemetContext context)
        {
            this._context = context;
        }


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
