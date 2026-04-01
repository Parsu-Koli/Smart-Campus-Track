using SCT_DAL.Models;
using System.Collections;

namespace SCT_DAL.Repository.Interface
{
    public interface ITeacherRepository
    {
        Task<IEnumerable> GetAllTeachers();
        Task<Teacher> GetByID(int id);
        Task<Teacher> CreateTeacher(Teacher teacher);
        Task UpdateTeacher(Teacher teacher);
        Task DeleteTeacher(int id);
    }
}
