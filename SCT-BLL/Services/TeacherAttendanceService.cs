using SCT_BLL.DTOs.TeacherAttendance;
using SCT_BLL.Interfaces;
using SCT_DAL.Models;
using SCT_DAL.Repository.Interface;

namespace SCT_BLL.Services
{
    public class TeacherAttendanceService(ITeacherAttendanceRepository repo) : ITeacherAttendanceService
    {
        private readonly ITeacherAttendanceRepository _repo = repo;

       

        public async Task<IEnumerable<TeacherAttendanceReadDTO>> GetAll()
        {
            var data = await _repo.GetAll();
            return data.Select(MapToDTO).ToList();
        }

        public async Task<TeacherAttendanceReadDTO> GetById(int id)
        {
            var entity = await _repo.GetById(id);
            return MapToDTO(entity);
        }

        public async Task<TeacherAttendanceReadDTO> Create(TeacherAttendanceCreateDTO dto)
        {
            var entity = new TeacherAttendance
            {
                TeacherId = dto.TeacherId,
                ClassId = dto.ClassId,
                Date = dto.Date,
                CheckInTime = dto.CheckInTime,
                CheckOutTime = dto.CheckOutTime,
                ScheduleId= dto.ScheduleId,
                IsActive = true
            };

            var created = await _repo.Create(entity);
            return MapToDTO(created);
        }

        public async Task<TeacherAttendanceReadDTO> Update(TeacherAttendanceUpdateDTO dto)
        {
            var entity = await _repo.GetById(dto.Id);

            entity.TeacherId = dto.TeacherId;
            entity.ClassId = dto.ClassId;
            entity.Date = dto.Date;
            entity.CheckInTime = dto.CheckInTime;
            entity.CheckOutTime = dto.CheckOutTime;
            entity.IsActive = dto.IsActive;

            await _repo.Update(entity);

            return MapToDTO(entity);
        }

        public async Task Delete(int id)
        {
            await _repo.Delete(id);
        }

        public async Task<IEnumerable<TeacherAttendanceReadDTO>> GetByTeacherId(int teacherId)
        {
            var data = await _repo.GetByTeacherId(teacherId);
            return data.Select(MapToDTO).ToList();
        }

        public async Task<IEnumerable<TeacherAttendanceReadDTO>> GetByClassId(int classId)
        {
            var data = await _repo.GetByClassId(classId);
            return data.Select(MapToDTO).ToList();
        }

        public async Task<IEnumerable<TeacherAttendanceReadDTO>> GetByDate(DateTime date)
        {
            var data = await _repo.GetByDate(date);
            return data.Select(MapToDTO).ToList();
        }

        private TeacherAttendanceReadDTO MapToDTO(TeacherAttendance a)
        {
            return new TeacherAttendanceReadDTO
            {
                Id = a.Id,
                TeacherId = a.TeacherId,
                TeacherName = a.Teacher?.Name ?? "N/A",
                ClassId = a.ClassId,
                ClassName = a.Class?.Name ?? "N/A",
                Date = a.Date,
                CheckInTime = a.CheckInTime,
                CheckOutTime = a.CheckOutTime,
                TotalHours = a.TotalHours,
                IsActive = a.IsActive
            };
        }
    }
}