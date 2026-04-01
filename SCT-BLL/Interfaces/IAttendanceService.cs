using SCT_BLL.DTOs.StudentAttendance;

namespace SCT_BLL.Interfaces
{
    public interface IAttendanceService
    {
        Task<IEnumerable<AttendanceReadDTO>> GetAllAttendance();
        Task<AttendanceReadDTO> GetAttendanceById(int id);
        Task<AttendanceReadDTO> CreateAttendance(AttendanceCreateDTO dto);
        Task<AttendanceReadDTO> UpdateAttendance(AttendanceUpdateDTO dto);
        Task DeleteAttendance(int id);

        Task<IEnumerable<AttendanceReadDTO>> GetByStudentId(int studentId);
        Task<IEnumerable<AttendanceReadDTO>> GetByClassId(int classId);
        Task<IEnumerable<AttendanceReadDTO>> GetByDate(DateTime date);
    }
}