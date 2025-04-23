using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kemet.BusinessLayer.Models;

namespace Kemet.BusinessLayer.Interfaces
{
    public interface IProjectRepository : IRepository<Project>
    {
        Task<IEnumerable<Project>> GetAllWithUserAsync();
        Task<Project> GetByIdWithUserAsync(int id);
    }
}
