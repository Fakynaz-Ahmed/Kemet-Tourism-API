using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kemet.BusinessLayer.Models;

namespace Kemet.BusinessLayer.Interfaces
{
    public interface IPaymentRepository : IRepository<Payment>
    {
        Task<IEnumerable<Payment>> GetPaymentsByTouristIdAsync(string touristId);
        Task<IEnumerable<Payment>>GetPaymentsByProviderIdAsync(string providerId);
        Task<Payment> GetPaymentWithDetailsByIdAsync(int id);
        Task<IEnumerable<Payment>>GetAllWithDetailsAsync();
    }
}
