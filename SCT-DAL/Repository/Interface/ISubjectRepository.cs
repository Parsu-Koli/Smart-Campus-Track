using SCT_DAL.Models;

namespace SCT_DAL.Repository.Interface
{
    public interface ISubjectRepository
    {
        Task<IEnumerable<Subject>> AllSubject();
        Task<Subject> GetById(int id);
        Task<Subject> AddSubjectAsync(Subject subject);
        Task UpdateSubject(Subject subject);
        Task DeleteSubject(int id);
    }
}
