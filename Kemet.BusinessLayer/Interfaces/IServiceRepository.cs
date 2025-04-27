using Kemet.BusinessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kemet.BusinessLayer.Interfaces
{
    public interface IServiceRepository : IRepository<Service>
    {

        public IEnumerable<Service> GetAllServices(bool IsTopRated = false);
        public Service? GetServiceById(int id);

        public void AddNewService(Service newService);

        public void UpdateService(Service service);
        public void DeleteService(Service service);

    }
}
