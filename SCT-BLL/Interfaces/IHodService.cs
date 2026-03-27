using SCT_BLL.DTOs.HOD;

namespace SCT_BLL.Interfaces
{
    public interface IHodService
    {
        Task<IEnumerable<HodDto>> GetAllAsync();
        Task<HodDto?> GetByIdAsync(int id);
        Task CreateAsync(CreateHodDto dto);
        Task UpdateAsync(int id, UpdateHodDto dto);
        Task DeleteAsync(int id);
    }
}