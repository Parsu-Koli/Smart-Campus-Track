using Microsoft.EntityFrameworkCore;
using SCT_DAL.Data;
using SCT_DAL.Models;
using SCT_DAL.Repository.Interface;

namespace SCT_DAL.Repository.Implementation
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly AppDbContext _context;

        public DepartmentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Department>> GetAllDepartments()
        {
            return await _context.Departments
                .Include(d => d.Hods)
                .Include(d => d.Courses)
                .Include(d => d.Classes)
                .ToListAsync();
        }

        public async Task<IEnumerable<Department>> GetActiveDepartments()
        {
            return await _context.Departments
                .Where(d => d.IsActive)
                .ToListAsync();
        }

        public async Task<Department> GetById(int id)
        {
            var dept = await _context.Departments
                .Include(d => d.Hods)
                .Include(d => d.Courses)
                .Include(d => d.Classes)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (dept == null)
                throw new KeyNotFoundException($"Department with ID {id} not found");

            return dept;
        }

        public async Task<Department> GetByCode(string code)
        {
            var dept = await _context.Departments
                .FirstOrDefaultAsync(d => d.Code == code);

            if (dept == null)
                throw new KeyNotFoundException($"Department with code '{code}' not found");

            return dept;
        }

        public async Task<Department> CreateDepartment(Department department)
        {
            await _context.Departments.AddAsync(department);
            await _context.SaveChangesAsync();
            return department;
        }

        public async Task UpdateDepartment(Department department)
        {
            _context.Departments.Update(department);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteDepartment(int id)
        {
            var dept = await _context.Departments.FindAsync(id);

            if (dept == null)
                throw new KeyNotFoundException($"Department with ID {id} not found");

            _context.Departments.Remove(dept);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsByName(string name)
        {
            return await _context.Departments
                .AnyAsync(d => d.Name.ToLower() == name.ToLower());
        }

        public async Task<bool> ExistsByCode(string code)
        {
            return await _context.Departments
                .AnyAsync(d => d.Code != null && d.Code.ToLower() == code.ToLower());
        }
    }
}