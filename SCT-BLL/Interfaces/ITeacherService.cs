using SCT_BLL.DTOs.Teacher;

namespace SCT_BLL.Interfaces
{
    public interface ITeacherService
    {
        Task<IEnumerable<TeacherReadDTO>> GetAllTeachersAsync();

        Task<TeacherReadDTO> GetTeacherByIdAsync(int id);

        Task<TeacherReadDTO> CreateTeacherAsync(TeacherCreateDTO dto);

        Task<TeacherReadDTO> UpdateTeacherAsync(TeacherUpdateDTO dto);

        Task DeleteTeacherAsync(int id);
    }
}
