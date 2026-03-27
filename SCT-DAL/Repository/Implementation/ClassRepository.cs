using Microsoft.EntityFrameworkCore;
using SCT_DAL.Data;
using SCT_DAL.Models;
using SCT_DAL.Repository.Interface;

namespace SCT_DAL.Repository.Implementation
{
    public class ClassRepository(AppDbContext context) : IClassRepository
    {
        private readonly AppDbContext _context = context;

        public IEnumerable<Class> GetAll()
        {
            return [.. _context.Classes
                .Include(d=>d.Department)
                .Include(c=>c.Course)];
        }

        public Class GetById(int id)
        {
            var result = _context.Classes
                .Include(d => d.Department)
                .Include(c => c.Course)
                .FirstOrDefault(c => c.Id == id);

            return result ?? throw new Exception("Class Not Found");
        }

        public void CreateClass(Class entity)
        {
            _context.Classes.Add(entity);
            _context.SaveChanges();
        }

        public void UpdateClass(Class entity)
        {
            _context.Classes.Update(entity);
            _context.SaveChanges();
        }

        public void DeleteClass(int id)
        {
            var result = _context.Classes.FirstOrDefault(c => c.Id == id);

            if (result != null)
            {
                _context.Classes.Remove(result);
                _context.SaveChanges();
            }
        }
    }
}
