using Microsoft.EntityFrameworkCore;
using SCT_DAL.Data;
using SCT_DAL.Models;
using SCT_DAL.Repository.Interface;

namespace SCT_DAL.Repository.Implementation
{
    public class AttendanceRepository : IAttendanceRepository
    {
        private readonly AppDbContext _context;

        public AttendanceRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Attendance>> GetAllAttendance()
        {
            return await _context.Attendances
                .Include(a => a.Student)
                .Include(a => a.Class)
                .Include(a => a.Subject)
                .ToListAsync();
        }

        public async Task<Attendance> GetById(int id)
        {
            var attendance = await _context.Attendances
                .Include(a => a.Student)
                .Include(a => a.Class)
                .Include(a => a.Subject)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (attendance == null)
                throw new KeyNotFoundException("Attendance not found");

            return attendance;
        }

        public async Task<Attendance> CreateAttendance(Attendance attendance)
        {
            await _context.Attendances.AddAsync(attendance);
            await _context.SaveChangesAsync();
            return attendance;
        }

        public async Task UpdateAttendance(Attendance attendance)
        {
            _context.Attendances.Update(attendance);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAttendance(int id)
        {
            var attendance = await _context.Attendances.FindAsync(id);

            if (attendance == null)
                throw new KeyNotFoundException("Attendance not found");

            _context.Attendances.Remove(attendance);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Attendance>> GetByStudentId(int studentId)
        {
            return await _context.Attendances
                .Where(a => a.StudentId == studentId)
                .Include(a => a.Subject)
                .Include(a => a.Class)
                .ToListAsync();
        }

        public async Task<IEnumerable<Attendance>> GetByClassId(int classId)
        {
            return await _context.Attendances
                .Where(a => a.ClassId == classId)
                .Include(a => a.Student)
                .Include(a => a.Subject)
                .ToListAsync();
        }

        public async Task<IEnumerable<Attendance>> GetByDate(DateTime date)
        {
            return await _context.Attendances
                .Where(a => a.Date.Date == date.Date)
                .Include(a => a.Student)
                .Include(a => a.Class)
                .Include(a => a.Subject)
                .ToListAsync();
        }
    }
}