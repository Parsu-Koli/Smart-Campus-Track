using SCT_DAL.Models;

namespace SCT_DAL.Repository.Interface
{
    public interface IScheduleRepository
    {
        Task<IEnumerable<Schedule>> GetAllSchedules();
        Task<Schedule> GetById(int id);
        Task<Schedule> CreateSchedule(Schedule schedule);
        Task UpdateSchedule(Schedule schedule);
        Task DeleteSchedule(int id);
    }
}
