using SCT_BLL.DTOs.Department;
using SCT_BLL.Interfaces;
using SCT_DAL.Models;
using SCT_DAL.Repository.Interface;

namespace SCT_BLL.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _repo;

        public DepartmentService(IDepartmentRepository repo)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
        }

        public async Task<IEnumerable<DepartmentReadDTO>> GetAllDepartments()
        {
            try
            {
                var data = await _repo.GetAllDepartments();

                return data.Select(d => new DepartmentReadDTO
                {
                    Id = d.Id,
                    Name = d.Name,
                    Code = d.Code,
                    IsActive = d.IsActive
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error fetching departments", ex);
            }
        }

        public async Task<IEnumerable<DepartmentReadDTO>> GetActiveDepartments()
        {
            try
            {
                var data = await _repo.GetActiveDepartments();

                return data.Select(d => new DepartmentReadDTO
                {
                    Id = d.Id,
                    Name = d.Name,
                    Code = d.Code,
                    IsActive = d.IsActive
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error fetching active departments", ex);
            }
        }

        public async Task<DepartmentReadDTO> GetDepartmentById(int id)
        {
            try
            {
                var d = await _repo.GetById(id);

                return new DepartmentReadDTO
                {
                    Id = d.Id,
                    Name = d.Name,
                    Code = d.Code,
                    IsActive = d.IsActive
                };
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error fetching department {id}", ex);
            }
        }

        public async Task<DepartmentReadDTO> CreateDepartment(DepartmentCreateDTO dto)
        {
            try
            {
                if (dto == null)
                    throw new ArgumentNullException(nameof(dto));

                // 🔥 Duplicate Name Check
                if (await _repo.ExistsByName(dto.Name))
                    throw new Exception("Department name already exists");

                // 🔥 Duplicate Code Check
                if (!string.IsNullOrEmpty(dto.Code) && await _repo.ExistsByCode(dto.Code))
                    throw new Exception("Department code already exists");

                var department = new Department
                {
                    Name = dto.Name,
                    Code = dto.Code,
                    IsActive = true
                };

                var created = await _repo.CreateDepartment(department);

                return new DepartmentReadDTO
                {
                    Id = created.Id,
                    Name = created.Name,
                    Code = created.Code,
                    IsActive = created.IsActive
                };
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error creating department", ex);
            }
        }

        public async Task<DepartmentReadDTO> UpdateDepartment(DepartmentUpdateDTO dto)
        {
            try
            {
                var existing = await _repo.GetById(dto.Id);

                // Duplicate check (ignore same record)
                if (existing.Name != dto.Name && await _repo.ExistsByName(dto.Name))
                    throw new Exception("Department name already exists");

                if (!string.IsNullOrEmpty(dto.Code) &&
                    existing.Code != dto.Code &&
                    await _repo.ExistsByCode(dto.Code))
                    throw new Exception("Department code already exists");

                existing.Name = dto.Name;
                existing.Code = dto.Code;
                existing.IsActive = dto.IsActive;

                await _repo.UpdateDepartment(existing);

                return new DepartmentReadDTO
                {
                    Id = existing.Id,
                    Name = existing.Name,
                    Code = existing.Code,
                    IsActive = existing.IsActive
                };
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error updating department {dto.Id}", ex);
            }
        }

        public async Task DeleteDepartment(int id)
        {
            try
            {
                // 🔥 Soft Delete (Professional way)
                var existing = await _repo.GetById(id);
                existing.IsActive = false;

                await _repo.UpdateDepartment(existing);
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error deleting department {id}", ex);
            }
        }
    }
}