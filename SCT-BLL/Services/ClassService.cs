using SCT_BLL.DTOs.Class;
using SCT_BLL.Interfaces;
using SCT_DAL.Models;
using SCT_DAL.Repository.Interface;

namespace SCT_BLL.Services
{
    public class ClassService(IClassRepository repo) : IClassService
    {
        private readonly IClassRepository _repo = repo;

        public IEnumerable<ClassReadDTO> GetClasses()
        {
            try
            {
                var classes = _repo.GetAll();

                return classes.Select(c => new ClassReadDTO
                {
                    Id = c.Id,
                    Name = c.Name,
                    Semester = c.Semester,
                    StudentsCount = c.StudentsCount,
                    DepartmentName = c.Department?.Name,
                    CourseName = c.Course?.Name,
                    IsActive = c.IsActive
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error while fetching classes", ex);
            }
        }

        public ClassDetailDTO GetByID(int id)
        {
            try
            {
                var c = _repo.GetById(id) ?? throw new KeyNotFoundException("Class not found");
                return new ClassDetailDTO
                {
                    Id = c.Id,
                    Name = c.Name,
                    Semester = c.Semester,
                    StudentsCount = c.StudentsCount,
                    DepartmentName = c.Department?.Name,
                    CourseName = c.Course?.Name,
                    CreatedAt = c.CreatedAt,
                    IsActive = c.IsActive
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error while fetching class with ID {id}", ex);
            }
        }

        public void CreateClass(ClassCreateDTO dto)
        {
            try
            {
                ArgumentNullException.ThrowIfNull(dto);

                if (string.IsNullOrWhiteSpace(dto.Name))
                    throw new Exception("Class Name is required");

                var entity = new Class
                {
                    Name = dto.Name!,
                    Semester = dto.Semester!,
                    StudentsCount = dto.StudentsCount,
                    DepartmentId = dto.DepartmentId,
                    CourseId = dto.CourseId,
                    CreatedAt = DateTime.Now,
                    IsActive = true
                };

                _repo.CreateClass(entity);
            }
            catch (Exception ex)
            {
                throw new Exception("Error while creating class", ex);
            }
        }

        public void UpdateClass(ClassUpdateDTO dto)
        {
            try
            {
                ArgumentNullException.ThrowIfNull(dto);

                var existing = _repo.GetById(dto.Id) ?? throw new KeyNotFoundException("Class not found");
                existing.Name = dto.Name!;
                existing.Semester = dto.Semester!;
                existing.StudentsCount = dto.StudentsCount;
                existing.DepartmentId = dto.DepartmentId;
                existing.CourseId = dto.CourseId;
                existing.IsActive = dto.IsActive;

                _repo.UpdateClass(existing);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error while updating class with ID {dto.Id}", ex);
            }
        }

        public void DeleteClass(int id)
        {
            try
            {
                var existing = _repo.GetById(id);

                if (existing == null)
                    throw new KeyNotFoundException("Class not found");

                _repo.DeleteClass(id);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error while deleting class with ID {id}", ex);
            }
        }
    }
}