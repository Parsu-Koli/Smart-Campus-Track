using Microsoft.EntityFrameworkCore;
using SCT_DAL.Data;
using SCT_DAL.Models;
using SCT_DAL.Repository.Interface;

namespace SCT_DAL.Repository.Implementation
{
    public class SubjectRepository(AppDbContext context) :ISubjectRepository
    {
        private readonly AppDbContext _context = context; 

        public async Task<IEnumerable<Subject>> AllSubject()
        {
            return await _context.Subjects
                .Include(c=> c.Class)
                .Include(t=> t.Teacher)
                .ToListAsync();
        }

        public async Task<Subject> GetById(int id)
        {
            var result = await _context.Subjects
                .Include(c => c.Class)
                .Include(t => t.Teacher)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (result == null)
            {
                throw new KeyNotFoundException("Enter Valid Subject Code");
            }

            return result;
        }

        public async Task<Subject> AddSubjectAsync(Subject subject)
        {
            await _context.Subjects.AddAsync(subject);
            await _context.SaveChangesAsync();
            return subject; 
        }

        public async Task UpdateSubject(Subject subject)
        {
            if (subject == null) return;

            _context.Subjects.Update(subject);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteSubject(int id)
        {
            var result = await _context.Subjects.FirstOrDefaultAsync(a=> a.Id==id);

            if (result != null)
            {
                _context.Remove(result);
                _context.SaveChanges();
            }
        }
    }
}
