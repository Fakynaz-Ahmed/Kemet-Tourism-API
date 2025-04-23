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
    public class ProjectRepository : Repository<Project>, IProjectRepository
    {
        private readonly KemetContext _context;
        public ProjectRepository(KemetContext context) : base(context) 
        {
            _context = context;
            
        }

        public async Task<IEnumerable<Project>> GetAllWithUserAsync()
        {
            return await _context.Projects
                .Include(p => p.User)
                .ToListAsync();
        }

        public async Task<Project> GetByIdWithUserAsync(int id)
        {
            return await _context.Projects
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
    }
