using Microsoft.EntityFrameworkCore;
using SCT_DAL.Data;
using SCT_DAL.Models;
using SCT_DAL.Repository.Interface;

namespace SCT_DAL.Repository.Implementation
{
    public class ScheduleRepository : IScheduleRepository
    {
        private readonly AppDbContext _context;

        public ScheduleRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Schedule>> GetAllSchedules()
        {
            return await _context.Schedules
                .Include(s => s.Subject)
                .Include(s => s.Class)
                .ToListAsync();
        }

        public async Task<Schedule> GetById(int id)
        {
            var schedule = await _context.Schedules
                .Include(s => s.Subject)
                .Include(s => s.Class)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (schedule == null)
                throw new KeyNotFoundException("Schedule not found");

            return schedule;
        }

        public async Task<Schedule> CreateSchedule(Schedule schedule)
        {
            await _context.Schedules.AddAsync(schedule);
            await _context.SaveChangesAsync();
            return schedule;
        }

        public async Task UpdateSchedule(Schedule schedule)
        {
            _context.Schedules.Update(schedule);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteSchedule(int id)
        {
            var schedule = await _context.Schedules.FindAsync(id);

            if (schedule == null)
                throw new KeyNotFoundException("Schedule not found");

            _context.Schedules.Remove(schedule);
            await _context.SaveChangesAsync();
        }
    }
}