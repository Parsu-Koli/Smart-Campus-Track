using SCT_DAL.Models;

namespace SCT_DAL.Repository.Interface
{
    public interface IDepartmentRepository
    {
        Task<IEnumerable<Department>> GetAllDepartments();
        Task<IEnumerable<Department>> GetActiveDepartments();

        Task<Department> GetById(int id);
        Task<Department> GetByCode(string code);

        Task<Department> CreateDepartment(Department department);
        Task UpdateDepartment(Department department);
        Task DeleteDepartment(int id);

        Task<bool> ExistsByName(string name);
        Task<bool> ExistsByCode(string code);
    }
}