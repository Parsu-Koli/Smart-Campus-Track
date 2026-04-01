using SCT_BLL.DTOs.Subject;
namespace SCT_BLL.Interfaces
{
    public interface ISubjectService
    {
        Task<IEnumerable<SubjectListDTO>> GetAllSubjectsAsync();

        Task<SubjectReadDTO> GetSubjectByIdAsync(int id);

        Task<SubjectReadDTO> CreateSubjectAsync(SubjectCreateDTO dto);

        Task<SubjectReadDTO> UpdateSubjectAsync(SubjectUpdateDTO dto);

        Task DeleteSubjectAsync(int id);
    }
}