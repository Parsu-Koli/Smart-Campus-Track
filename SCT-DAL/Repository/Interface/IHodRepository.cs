using SCT_DAL.Models;

namespace SCT_DAL.Repository.Interface
{
    public interface IHodRepository
    {
        Task<IEnumerable<Hod>> GetAllAsync();
        Task<Hod?> GetByIdAsync(int id);
        Task AddAsync(Hod hod);
        void Update(Hod hod);
        void Delete(Hod hod);
        Task SaveAsync();
    }
}