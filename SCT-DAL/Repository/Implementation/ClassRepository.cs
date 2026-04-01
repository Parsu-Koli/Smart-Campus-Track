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
            return _context.Classes
                .Include(c => c.Department)
                .Include(c => c.Course)
                .Include(c => c.Students) // 🔥 Required for count
                .Select(c => new Class
                {
                    Id = c.Id,
                    Name = c.Name,
                    DepartmentId = c.DepartmentId,
                    Department = c.Department,
                    CourseId = c.CourseId,
                    Course = c.Course,
                    Semester = c.Semester,
                    StudentsCount = c.Students != null ? c.Students.Count : 0, // ✅ Dynamic count
                    CreatedAt = c.CreatedAt,
                    IsActive = c.IsActive
                })
                .ToList();
        }

        public Class GetById(int id)
        {
            var result = _context.Classes
                .Include(c => c.Department)
                .Include(c => c.Course)
                .Include(c => c.Students) // 🔥 Required
                .Where(c => c.Id == id)
                .Select(c => new Class
                {
                    Id = c.Id,
                    Name = c.Name,
                    DepartmentId = c.DepartmentId,
                    Department = c.Department,
                    CourseId = c.CourseId,
                    Course = c.Course,
                    Semester = c.Semester,
                    StudentsCount = c.Students != null ? c.Students.Count : 0,
                    CreatedAt = c.CreatedAt,
                    IsActive = c.IsActive
                })
                .FirstOrDefault();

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
