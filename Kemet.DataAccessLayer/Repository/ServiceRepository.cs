using Kemet.BusinessLayer.Interfaces;
using Kemet.BusinessLayer.Models;
using Kemet.BusinessLayer.Repository;
using Kemet.DataAccessLayer.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Kemet.DataAccessLayer.Repository
{
    public class ServiceRepository : Repository<Service>, IServiceRepository
    {

        public ServiceRepository(KemetContext dbcontext) : base(dbcontext)
        {
        }

        public IEnumerable<Service> GetAllServices(bool IsTopRated= false)
        {
            IEnumerable<Service> services;
            if (IsTopRated)
            {
                services = _context.Set<Service>().Include(s => s.Bookings)
                                                  .ThenInclude(b => b.Review).ToList();
            }
            else
            {
               services = _context.Set<Service>().ToList();

            }
            return services;
        }

        public Service? GetServiceById(int id)
        {
            //var service = _dbcontext.Set<Service>().Find(id);
            var service = _context.Services
                         .Include(s => s.Provider)
                         .Include(s => s.Places)
                         .Include(s => s.Bookings)
                         .ThenInclude(b => b.Review)
                         .FirstOrDefault(s => s.Id == id);
            return service;
        }


        public void AddNewService(Service newService)
        {
            _context.Set<Service>().Add(newService);
        }

        public void UpdateService(Service service)
        {
            _context.Update(service);
        }

        public void DeleteService(Service service)
        {
            _context.Remove(service);   
        }
    }

}

