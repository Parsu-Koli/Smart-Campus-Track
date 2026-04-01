using SCT_DAL.Models;

namespace SCT_DAL.Repository.Interface
{
    public interface IAttendanceRepository
    {
        Task<IEnumerable<Attendance>> GetAllAttendance();
        Task<Attendance> GetById(int id);
        Task<Attendance> CreateAttendance(Attendance attendance);
        Task UpdateAttendance(Attendance attendance);
        Task DeleteAttendance(int id);

        Task<IEnumerable<Attendance>> GetByStudentId(int studentId);
        Task<IEnumerable<Attendance>> GetByClassId(int classId);
        Task<IEnumerable<Attendance>> GetByDate(DateTime date);
    }
}