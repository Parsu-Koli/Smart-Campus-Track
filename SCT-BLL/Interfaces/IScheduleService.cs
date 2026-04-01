using SCT_BLL.DTOs.Schedule;

namespace SCT_BLL.Interfaces
{
    public interface IScheduleService
    {
        Task<IEnumerable<ScheduleReadDTO>> GetAllSchedules();
        Task<ScheduleReadDTO> GetScheduleById(int id);
        Task<ScheduleReadDTO> CreateSchedule(ScheduleCreateDTO dto);
        Task<ScheduleReadDTO> UpdateSchedule(ScheduleUpdateDTO dto);
        Task DeleteSchedule(int id);
    }
}