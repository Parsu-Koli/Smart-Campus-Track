using SCT_BLL.DTOs.TeacherAttendance;

namespace SCT_BLL.Interfaces
{
    public interface ITeacherAttendanceService
    {
        Task<IEnumerable<TeacherAttendanceReadDTO>> GetAll();
        Task<TeacherAttendanceReadDTO> GetById(int id);
        Task<TeacherAttendanceReadDTO> Create(TeacherAttendanceCreateDTO dto);
        Task<TeacherAttendanceReadDTO> Update(TeacherAttendanceUpdateDTO dto);
        Task Delete(int id);
        Task<IEnumerable<TeacherAttendanceReadDTO>> GetByTeacherId(int teacherId);
        Task<IEnumerable<TeacherAttendanceReadDTO>> GetByClassId(int classId);
        Task<IEnumerable<TeacherAttendanceReadDTO>> GetByDate(DateTime date);
    }
}