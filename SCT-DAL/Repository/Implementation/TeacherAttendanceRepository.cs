using Microsoft.EntityFrameworkCore;
using SCT_DAL.Data;
using SCT_DAL.Models;
using SCT_DAL.Repository.Interface;

namespace SCT_DAL.Repository.Implementation
{
    public class TeacherAttendanceRepository : ITeacherAttendanceRepository
    {
        private readonly AppDbContext _context;

        public TeacherAttendanceRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TeacherAttendance>> GetAll()
        {
            return await _context.TeacherAttendances
                .Include(t => t.Teacher)
                .Include(c => c.Class)
                .ToListAsync();
        }

        public async Task<TeacherAttendance> GetById(int id)
        {
            var entity = await _context.TeacherAttendances
                .Include(t => t.Teacher)
                .Include(c => c.Class)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (entity == null) throw new KeyNotFoundException("Teacher attendance not found");
            return entity;
        }

        public async Task<TeacherAttendance> Create(TeacherAttendance entity)
        {
            await _context.TeacherAttendances.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task Update(TeacherAttendance entity)
        {
            _context.TeacherAttendances.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            var entity = await GetById(id);
            _context.TeacherAttendances.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<TeacherAttendance>> GetByTeacherId(int teacherId)
        {
            var data = await _context.TeacherAttendances
                .Include(t => t.Teacher)
                .Include(c => c.Class)
                .Where(a => a.TeacherId == teacherId)
                .ToListAsync();

            if (!data.Any()) throw new KeyNotFoundException("No attendance found for this teacher");
            return data;
        }

        public async Task<IEnumerable<TeacherAttendance>> GetByClassId(int classId)
        {
            var data = await _context.TeacherAttendances
                .Include(t => t.Teacher)
                .Include(c => c.Class)
                .Where(a => a.ClassId == classId)
                .ToListAsync();

            if (!data.Any()) throw new KeyNotFoundException("No attendance found for this class");
            return data;
        }

        public async Task<IEnumerable<TeacherAttendance>> GetByDate(DateTime date)
        {
            var data = await _context.TeacherAttendances
                .Include(t => t.Teacher)
                .Include(c => c.Class)
                .Where(a => a.Date.Date == date.Date)
                .ToListAsync();

            if (!data.Any()) throw new KeyNotFoundException("No attendance found for this date");
            return data;
        }
    }
}