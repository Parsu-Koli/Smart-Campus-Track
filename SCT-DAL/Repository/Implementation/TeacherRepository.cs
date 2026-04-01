using Microsoft.EntityFrameworkCore;
using SCT_DAL.Data;
using SCT_DAL.Models;
using SCT_DAL.Repository.Interface;
using System.Collections;

namespace SCT_DAL.Repository.Implementation
{
    public class TeacherRepository(AppDbContext context) : ITeacherRepository
    {
        private readonly AppDbContext _context = context;

        public async Task<IEnumerable> GetAllTeachers()
        {
            return await _context.Teachers
                .Include(a=>a.Hod)
                .ToListAsync();
        }

        public async Task<Teacher> GetByID(int id)
        {
            var result = await _context.Teachers
                .Include(a=>a.Hod)
                .FirstOrDefaultAsync(a=>a.Id == id);
            return result ?? throw new KeyNotFoundException("Enter valid Id");
        }

        public async Task<Teacher> CreateTeacher(Teacher teacher) 
        {
            await _context.Teachers.AddAsync(teacher);
            await _context.SaveChangesAsync();
            return teacher;
        }

        public async Task UpdateTeacher(Teacher teacher)
        {
            _context.Teachers.Update(teacher);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteTeacher(int id)
        {
            var teacher = await _context.Teachers.FirstOrDefaultAsync(t => t.Id == id);

            if (teacher == null)
                throw new KeyNotFoundException("Enter valid Teacher ID");

            _context.Teachers.Remove(teacher);
            await _context.SaveChangesAsync();
        }
    }
}
