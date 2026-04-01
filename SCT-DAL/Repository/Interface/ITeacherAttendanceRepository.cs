using SCT_DAL.Models;

namespace SCT_DAL.Repository.Interface
{
    public interface ITeacherAttendanceRepository
    {
        Task<IEnumerable<TeacherAttendance>> GetAll();
        Task<TeacherAttendance> GetById(int id);
        Task<TeacherAttendance> Create(TeacherAttendance entity);
        Task Update(TeacherAttendance entity);
        Task Delete(int id);
        Task<IEnumerable<TeacherAttendance>> GetByTeacherId(int teacherId);
        Task<IEnumerable<TeacherAttendance>> GetByClassId(int classId);
        Task<IEnumerable<TeacherAttendance>> GetByDate(DateTime date);
    }
}