using SCT_BLL.DTOs.StudentAttendance;
using SCT_BLL.Interfaces;
using SCT_DAL.Models;
using SCT_DAL.Repository.Interface;

namespace SCT_BLL.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IAttendanceRepository _attendanceRepository;

        public AttendanceService(IAttendanceRepository attendanceRepository)
        {
            _attendanceRepository = attendanceRepository ?? throw new ArgumentNullException(nameof(attendanceRepository));
        }

        public async Task<IEnumerable<AttendanceReadDTO>> GetAllAttendance()
        {
            try
            {
                var data = await _attendanceRepository.GetAllAttendance();
                return data.Select(a => MapToDTO(a)).ToList();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error fetching all attendance records", ex);
            }
        }

        public async Task<AttendanceReadDTO> GetAttendanceById(int id)
        {
            try
            {
                var a = await _attendanceRepository.GetById(id);
                return MapToDTO(a);
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error fetching attendance with ID {id}", ex);
            }
        }

        public async Task<AttendanceReadDTO> CreateAttendance(AttendanceCreateDTO dto)
        {
            try
            {
                if (dto == null)
                    throw new ArgumentNullException(nameof(dto));

                var attendance = new Attendance
                {
                    StudentId = dto.StudentId,
                    ClassId = dto.ClassId,
                    SubjectId = dto.SubjectId,
                    Date = dto.Date,
                    Period = dto.Period,
                    ScheduleId = dto.ScheduleId,
                    Status = dto.Status
                };

                var created = await _attendanceRepository.CreateAttendance(attendance);
                return MapToDTO(created);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error creating attendance", ex);
            }
        }

        public async Task<AttendanceReadDTO> UpdateAttendance(AttendanceUpdateDTO dto)
        {
            try
            {
                if (dto == null)
                    throw new ArgumentNullException(nameof(dto));

                var attendance = await _attendanceRepository.GetById(dto.Id);

                attendance.StudentId = dto.StudentId;
                attendance.ClassId = dto.ClassId;
                attendance.SubjectId = dto.SubjectId;
                attendance.Date = dto.Date;
                attendance.Period = dto.Period;
                attendance.Status = dto.Status;

                await _attendanceRepository.UpdateAttendance(attendance);

                return MapToDTO(attendance);
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error updating attendance with ID {dto.Id}", ex);
            }
        }

        public async Task DeleteAttendance(int id)
        {
            try
            {
                await _attendanceRepository.DeleteAttendance(id);
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error deleting attendance with ID {id}", ex);
            }
        }

        public async Task<IEnumerable<AttendanceReadDTO>> GetByStudentId(int studentId)
        {
            try
            {
                var data = await _attendanceRepository.GetByStudentId(studentId);

                if (data == null || !data.Any())
                    throw new KeyNotFoundException($"No attendance found for Student ID {studentId}");

                return data.Select(a => MapToDTO(a)).ToList();
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error fetching attendance for student {studentId}", ex);
            }
        }

        public async Task<IEnumerable<AttendanceReadDTO>> GetByClassId(int classId)
        {
            try
            {
                var data = await _attendanceRepository.GetByClassId(classId);

                if (data == null || !data.Any())
                    throw new KeyNotFoundException($"No attendance found for Class ID {classId}");

                return data.Select(a => MapToDTO(a)).ToList();
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error fetching attendance for class {classId}", ex);
            }
        }

        public async Task<IEnumerable<AttendanceReadDTO>> GetByDate(DateTime date)
        {
            try
            {
                var data = await _attendanceRepository.GetByDate(date);

                if (data == null || !data.Any())
                    throw new KeyNotFoundException($"No attendance found for Date {date:yyyy-MM-dd}");

                return data.Select(a => MapToDTO(a)).ToList();
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error fetching attendance for date {date}", ex);
            }
        }

        private AttendanceReadDTO MapToDTO(Attendance a)
        {
            return new AttendanceReadDTO
            {
                Id = a.Id,
                StudentId = a.StudentId,
                StudentName = a.Student?.Name ?? "N/A",
                ClassId = a.ClassId,
                ClassName = a.Class?.Name ?? "N/A",
                SubjectId = a.SubjectId,
                SubjectName = a.Subject?.Name ?? "N/A",
                Date = a.Date,
                Period = a.Period,
                Status = a.Status
            };
        }
    }
}