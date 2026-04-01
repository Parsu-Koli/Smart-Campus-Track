using SCT_BLL.DTOs.Teacher;
using SCT_BLL.Interfaces;
using SCT_DAL.Models;
using SCT_DAL.Repository.Interface;
using Microsoft.AspNetCore.Http;
namespace SCT_BLL.Services
{
    public class TeacherService : ITeacherService
    {
        private readonly ITeacherRepository _teacherRepository;
        private readonly string _uploadsFolderPath;

        public TeacherService(ITeacherRepository teacherRepository)
        {
            _teacherRepository = teacherRepository ?? throw new ArgumentNullException(nameof(teacherRepository));
            _uploadsFolderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/Teachers");

            if (!Directory.Exists(_uploadsFolderPath))
                Directory.CreateDirectory(_uploadsFolderPath);
        }

        public async Task<IEnumerable<TeacherReadDTO>> GetAllTeachersAsync()
        {
            try
            {
                var teachers = await _teacherRepository.GetAllTeachers();
                return (teachers as IEnumerable<Teacher>)?.Select(t => new TeacherReadDTO
                {
                    Id = t.Id,
                    Name = t.Name,
                    EmployeeId = t.EmployeeId,
                    Email = t.Email,
                    Phone = t.Phone,
                    Department=t.Department,
                    HodId = t.HodId,
                    HodName = t.Hod.FullName,
                    CreatedAt = t.CreatedAt,
                    IsActive = t.IsActive,
                    Marksheet10Path = t.Marksheet10Path,
                    Marksheet12Path = t.Marksheet12Path,
                    DegreeCertificatePath = t.DegreeCertificatePath
                }).ToList() ?? new List<TeacherReadDTO>();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to fetch teachers", ex);
            }
        }

        public async Task<TeacherReadDTO> GetTeacherByIdAsync(int id)
        {
            try
            {
                var teacher = await _teacherRepository.GetByID(id);
                if (teacher == null)
                    throw new KeyNotFoundException("Teacher not found");

                return new TeacherReadDTO
                {
                    Id = teacher.Id,
                    Name = teacher.Name,
                    EmployeeId = teacher.EmployeeId,
                    Email = teacher.Email,
                    Department = teacher.Department,
                    Phone = teacher.Phone,
                    HodId = teacher.HodId,
                    HodName = teacher.Hod.FullName,
                    CreatedAt = teacher.CreatedAt,
                    IsActive = teacher.IsActive,
                    Marksheet10Path = teacher.Marksheet10Path,
                    Marksheet12Path = teacher.Marksheet12Path,
                    DegreeCertificatePath = teacher.DegreeCertificatePath
                };
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Failed to fetch teacher with ID {id}", ex);
            }
        }

        public async Task<TeacherReadDTO> CreateTeacherAsync(TeacherCreateDTO dto)
        {
            try
            {
                if (dto == null)
                {
                    throw new ArgumentNullException(nameof(dto));
                }

                var teacher = new Teacher
                {
                    Name = dto.Name,
                    EmployeeId = dto.EmployeeId,
                    Email = dto.Email,
                    Phone = dto.Phone,
                    HodId = dto.HodId,
                    Department=dto.Department,
                    PasswordHash = dto.Password,
                    CreatedAt = DateTime.Now,
                    IsActive = true,
                    Marksheet10Path = SaveFile(dto.Marksheet10),
                    Marksheet12Path = SaveFile(dto.Marksheet12),
                    DegreeCertificatePath = SaveFile(dto.DegreeCertificate)
                };

                var created = await _teacherRepository.CreateTeacher(teacher);

                return new TeacherReadDTO
                {
                    Id = created.Id,
                    Name = created.Name,
                    EmployeeId = created.EmployeeId,
                    Email = created.Email,
                    Phone = created.Phone,
                    HodId = created.HodId,
                    CreatedAt = created.CreatedAt,
                    IsActive = created.IsActive,
                    Marksheet10Path = created.Marksheet10Path,
                    Marksheet12Path = created.Marksheet12Path,
                    DegreeCertificatePath = created.DegreeCertificatePath
                };
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to create teacher", ex);
            }
        }

        public async Task<TeacherReadDTO> UpdateTeacherAsync(TeacherUpdateDTO dto)
        {
            try
            {
                var teacher = await _teacherRepository.GetByID(dto.Id);
                if (teacher == null)
                    throw new KeyNotFoundException("Teacher not found");

                teacher.Name = dto.Name;
                teacher.Email = dto.Email;
                teacher.Phone = dto.Phone;
                teacher.IsActive = dto.IsActive;

                if (dto.Marksheet10 != null)
                    teacher.Marksheet10Path = SaveFile(dto.Marksheet10);
                if (dto.Marksheet12 != null)
                    teacher.Marksheet12Path = SaveFile(dto.Marksheet12);
                if (dto.DegreeCertificate != null)
                    teacher.DegreeCertificatePath = SaveFile(dto.DegreeCertificate);

                await _teacherRepository.UpdateTeacher(teacher);

                return new TeacherReadDTO
                {
                    Id = teacher.Id,
                    Name = teacher.Name,
                    EmployeeId = teacher.EmployeeId,
                    Email = teacher.Email,
                    Phone = teacher.Phone,
                    HodId = teacher.HodId,
                    CreatedAt = teacher.CreatedAt,
                    IsActive = teacher.IsActive,
                    Marksheet10Path = teacher.Marksheet10Path,
                    Marksheet12Path = teacher.Marksheet12Path,
                    DegreeCertificatePath = teacher.DegreeCertificatePath
                };
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Failed to update teacher with ID {dto.Id}", ex);
            }
        }

        public async Task DeleteTeacherAsync(int id)
        {
            try
            {
                await _teacherRepository.DeleteTeacher(id);
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Failed to delete teacher with ID {id}", ex);
            }
        }

        private string? SaveFile(IFormFile? file)
        {
            if (file == null) return null;

            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            var fullPath = Path.Combine(_uploadsFolderPath, fileName);

            using var stream = new FileStream(fullPath, FileMode.Create);
            file.CopyTo(stream);

            return "/uploads/Teachers/" + fileName;
        }
    }
}