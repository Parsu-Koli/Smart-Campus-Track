using SCT_BLL.DTOs.Department;

namespace SCT_BLL.Interfaces
{
    public interface IDepartmentService
    {
        Task<IEnumerable<DepartmentReadDTO>> GetAllDepartments();
        Task<IEnumerable<DepartmentReadDTO>> GetActiveDepartments();

        Task<DepartmentReadDTO> GetDepartmentById(int id);
        Task<DepartmentReadDTO> CreateDepartment(DepartmentCreateDTO dto);
        Task<DepartmentReadDTO> UpdateDepartment(DepartmentUpdateDTO dto);
        Task DeleteDepartment(int id);
    }
}