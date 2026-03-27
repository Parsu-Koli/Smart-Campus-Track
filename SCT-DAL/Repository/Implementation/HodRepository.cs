using Microsoft.EntityFrameworkCore;
using SCT_DAL.Data;
using SCT_DAL.Models;
using SCT_DAL.Repository.Interface;

namespace SCT_DAL.Repository.Implementation
{
    public class HodRepository : IHodRepository
    {
        private readonly AppDbContext _context;

        public HodRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Hod>> GetAllAsync()
        {
            return await _context.Hods
                .Include(h => h.Department)
                .ToListAsync();
        }

        public async Task<Hod?> GetByIdAsync(int id)
        {
            return await _context.Hods
                .Include(h => h.Department)
                .FirstOrDefaultAsync(h => h.Id == id);
        }

        public async Task AddAsync(Hod hod)
        {
            await _context.Hods.AddAsync(hod);
        }

        public void Update(Hod hod)
        {
            _context.Hods.Update(hod);
        }

        public void Delete(Hod hod)
        {
            _context.Hods.Remove(hod);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}