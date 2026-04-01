using Microsoft.AspNetCore.Http;
using SCT_BLL.DTOs.Student;
using SCT_BLL.Interfaces;
using SCT_DAL.Models;
using SCT_DAL.Repository.Implementation;
using SCT_DAL.Repository.Interface;

namespace SCT_BLL.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IClassRepository _classRepository;
        private readonly string _uploadsFolderPath;

        public StudentService(IStudentRepository studentRepository, IClassRepository classRepository)
        {
            _studentRepository = studentRepository;
            _classRepository = classRepository;
            // Set folder path for file uploads
            _uploadsFolderPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot/uploads/Students");

            if (!Directory.Exists(_uploadsFolderPath))
                Directory.CreateDirectory(_uploadsFolderPath);
        }

        // ========================= GET ALL =========================
        public IEnumerable<StudentListDTO> GetAllStudents()
        {
            try
            {
                var students = _studentRepository.AllStudents();

                return students.Select(s => new StudentListDTO
                {
                    Id = s.Id,
                    Name = s.Name,
                    RollNumber = s.RollNumber,
                    Attendance = s.Attendance,
                    IsActive = s.IsActive
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to retrieve all students.", ex);
            }
        }

        // ========================= GET BY ID =========================
        public StudentReadDTO GetStudentById(int id)
        {
            try
            {
                var student = _studentRepository.GetByID(id);

                return new StudentReadDTO
                {
                    Id = student.Id,
                    Name = student.Name,
                    RollNumber = student.RollNumber,
                    ClassId = student.ClassId,
                    ClassName = student.Class?.Name,
                    DepartmentId = student.DepartmentId,
                    DepartmentName = student.Department?.Name,
                    Attendance = student.Attendance,
                    Email = student.Email,
                    Phone = student.Phone,
                    Marksheet10Path = student.Marksheet10Path,
                    Marksheet12Path = student.Marksheet12Path,
                    TransferCertificatePath = student.TransferCertificatePath,
                    CreatedAt = student.CreatedAt,
                    IsActive = student.IsActive
                };
            }
            catch (KeyNotFoundException)
            {
                throw new KeyNotFoundException($"Student with ID {id} was not found.");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error occurred while retrieving student with ID {id}.", ex);
            }
        }

        // ========================= CREATE =========================
        public void CreateStudent(StudentCreateDTO dto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.Name))
                    throw new ArgumentException("Student name is required.");

                var student = new Student
                {
                    Name = dto.Name,
                    RollNumber = dto.RollNumber,
                    ClassId = dto.ClassId,
                    DepartmentId = dto.DepartmentId,
                    Attendance = dto.Attendance,
                    Email = dto.Email,
                    Phone = dto.Phone,
                    CreatedAt = DateTime.Now,
                    IsActive = true,

                    Marksheet10Path = SaveFile(dto.Marksheet10),
                    Marksheet12Path = SaveFile(dto.Marksheet12),
                    TransferCertificatePath = SaveFile(dto.TransferCertificate)
                };

                _studentRepository.AddStudent(student);

                var classData = _classRepository.GetById(dto.ClassId);
                classData.StudentsCount += 1;
                _classRepository.UpdateClass(classData);
            }
            catch (Exception ex)
            {
                throw new Exception("Error occurred while creating a new student.", ex);
            }
        }

        // ========================= UPDATE =========================
        public void UpdateStudent(StudentUpdateDTO dto)
        {
            try
            {
                var existing = _studentRepository.GetByID(dto.Id)
                    ?? throw new KeyNotFoundException($"Student with ID {dto.Id} not found.");

                existing.Name = dto.Name;
                existing.RollNumber = dto.RollNumber;
                existing.ClassId = dto.ClassId;
                existing.DepartmentId = dto.DepartmentId;
                existing.Attendance = dto.Attendance;
                existing.Email = dto.Email;
                existing.Phone = dto.Phone;
                existing.IsActive = dto.IsActive;

                if (dto.Marksheet10 != null)
                    existing.Marksheet10Path = SaveFile(dto.Marksheet10);
                if (dto.Marksheet12 != null)
                    existing.Marksheet12Path = SaveFile(dto.Marksheet12);
                if (dto.TransferCertificate != null)
                    existing.TransferCertificatePath = SaveFile(dto.TransferCertificate);

                _studentRepository.UpdateStudent(existing);
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error occurred while updating student with ID {dto.Id}.", ex);
            }
        }

        // ========================= DELETE =========================
        public void DeleteStudent(int id)
        {
            try
            {
                var student = _studentRepository.GetByID(id)
                    ?? throw new KeyNotFoundException($"Student with ID {id} not found.");

                _studentRepository.DeleteStudent(id);
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error occurred while deleting student with ID {id}.", ex);
            }
        }

        // ========================= FILE SAVE =========================
        private string? SaveFile(IFormFile? file)
        {
            if (file == null) return null;

            try
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                var fullPath = Path.Combine(_uploadsFolderPath, fileName);

                using var stream = new FileStream(fullPath, FileMode.Create);
                file.CopyTo(stream);

                return "/uploads/Students/" + fileName;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to save file {file?.FileName}.", ex);
            }
        }
    }
}