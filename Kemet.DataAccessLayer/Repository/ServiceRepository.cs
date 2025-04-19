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
        private readonly KemetContext _dbcontext;

        public ServiceRepository(KemetContext dbcontext) : base(dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public IEnumerable<Service> GetAllServices()
        {
            var services = _dbcontext.Set<Service>().ToList();
            return services;
        }

        public Service? GetServiceById(int id)
        {
            //var service = _dbcontext.Set<Service>().Find(id);
            var service = _dbcontext.Services
                         .Include(s => s.Provider)
                         .Include(s => s.PlaceTrips)
                         .Include(s => s.Bookings)
                         .ThenInclude(b => b.Review)
                         .FirstOrDefault(s => s.Id == id);
            return service;
        }


        public void AddNewService(Service newService)
        {
            _dbcontext.Set<Service>().Add(newService);
        }

        public void UpdateService(Service service)
        {
            _dbcontext.Update(service);
        }
    }

}

