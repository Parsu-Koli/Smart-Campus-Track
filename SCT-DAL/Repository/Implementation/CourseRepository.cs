using Microsoft.EntityFrameworkCore;
using SCT_DAL.Data;
using SCT_DAL.Models;
using SCT_DAL.Repository.Interface;
namespace SCT_DAL.Repository.Implementation
{
    public class CourseRepository(AppDbContext context): ICourseRepository
    {
        private readonly AppDbContext _context = context;

        public IEnumerable<Course> GetAll()
        {
            return [.. _context.Courses
                .Include(c => c.Department)
                .Include(c => c.Hod)];
        }

        public Course GetById(int id)
        {
            var course = _context.Courses
                .Include(c => c.Department)
                .Include(c => c.Hod)
                .FirstOrDefault(c => c.Id == id);

            return course ?? throw new Exception("Course not found");
        }

        public void Add(Course course)
        {
            _context.Courses.Add(course);
            _context.SaveChanges();
        }

        public void Update(Course course)
        {
            _context.Update(course);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var result = _context.Courses.Find(id);
            if (result != null)
            {
                _context.Remove(result);
                _context.SaveChanges();
            }
        }
    }
}
