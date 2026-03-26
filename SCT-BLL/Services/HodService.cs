using SCT_BLL.DTOs;
using SCT_BLL.Interfaces;
using SCT_DAL.Models;
using SCT_DAL.Repository.Interface;

namespace SCT_BLL.Services
{
    public class HodService(IHodRepository repository) : IHodService
    {
        private readonly IHodRepository _repository = repository;

        public async Task<IEnumerable<HodDto>> GetAllAsync()
        {
            var hods = await _repository.GetAllAsync();

            return hods.Select(h => new HodDto
            {
                Id = h.Id,
                FullName = h.FullName,
                Email = h.Email,
                Username = h.Username,
                PhoneNumber = h.PhoneNumber,
                DepartmentId = h.DepartmentId,
                Role = h.Role,
                IsActive = h.IsActive
            });
        }

        public async Task<HodDto?> GetByIdAsync(int id)
        {
            var h = await _repository.GetByIdAsync(id);

            if (h == null) return null;

            return new HodDto
            {
                Id = h.Id,
                FullName = h.FullName,
                Email = h.Email,
                Username = h.Username,
                PhoneNumber = h.PhoneNumber,
                DepartmentId = h.DepartmentId,
                Role = h.Role,
                IsActive = h.IsActive
            };
        }

        public async Task CreateAsync(CreateHodDto dto)
        {
            var hod = new Hod
            {
                FullName = dto.FullName,
                Email = dto.Email,
                Username = dto.Username,
                PasswordHash = dto.Password,
                PhoneNumber = dto.PhoneNumber,
                DepartmentId = dto.DepartmentId,
                CreatedAt = DateTime.Now,
                IsActive = true
            };

            await _repository.AddAsync(hod);
            await _repository.SaveAsync();
        }

        public async Task UpdateAsync(int id, UpdateHodDto dto)
        {
            var hod = await _repository.GetByIdAsync(id) ?? throw new Exception("HOD not found");
            hod.FullName = dto.FullName;
            hod.PhoneNumber = dto.PhoneNumber;
            hod.IsActive = dto.IsActive;

            _repository.Update(hod);
            await _repository.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var hod = await _repository.GetByIdAsync(id) ?? throw new Exception("HOD not found");
            _repository.Delete(hod);
            await _repository.SaveAsync();
        }
    }
}