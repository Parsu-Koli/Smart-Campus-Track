using Microsoft.EntityFrameworkCore;
using SCT_DAL.Data;
using SCT_DAL.Models;
using SCT_DAL.Repository.Interface;

namespace SCT_DAL.Repository.Implementation
{
    public class StudentRepository(AppDbContext context) : IStudentRepository
    {
        private readonly AppDbContext _context = context;

        public IEnumerable<Student> AllStudents()
        {
            return _context.Students
                .Include(s => s.Class)
                .Include(s => s.Department)
                .ToList();
        }


        public Student GetByID(int id)
        {
            var result= _context.Students
                .Include(s => s.Class)
                .Include(s => s.Department)
                .FirstOrDefault(c => c.Id == id);

            return result ?? throw new KeyNotFoundException("Enter Valid Student ID");
        }

        public void AddStudent(Student student)
        {
            _context.Students.Add(student);
            _context.SaveChanges();
        }

        public void UpdateStudent(Student student)
        {
            _context.Students.Update(student);
            _context.SaveChanges();
        }

        public void DeleteStudent(int id)
        {
            var verifyStudent = _context.Students.Find(id);
            if (verifyStudent != null)
            {
                _context.Students.Remove(verifyStudent);
                _context.SaveChanges();
            }
        }
    }
}
