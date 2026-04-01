using SCT_BLL.DTOs.Schedule;
using SCT_BLL.Interfaces;
using SCT_DAL.Models;
using SCT_DAL.Repository.Interface;

namespace SCT_BLL.Services
{
    public class ScheduleService : IScheduleService
    {
        private readonly IScheduleRepository _scheduleRepository;

        public ScheduleService(IScheduleRepository scheduleRepository)
        {
            _scheduleRepository = scheduleRepository;
        }

        public async Task<IEnumerable<ScheduleReadDTO>> GetAllSchedules()
        {
            try
            {
                var schedules = await _scheduleRepository.GetAllSchedules();

                return schedules.Select(s => new ScheduleReadDTO
                {
                    Id = s.Id,
                    Day = s.Day,
                    Period = s.Period,
                    StartTime = s.StartTime,
                    EndTime = s.EndTime,
                    SubjectId = s.SubjectId,
                    SubjectName = s.Subject?.Name ?? "N/A",
                    ClassId = s.ClassId,
                    ClassName = s.Class?.Name ?? "N/A",
                    CreatedAt = s.CreatedAt,
                    IsActive = s.IsActive
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error fetching schedules", ex);
            }
        }

        public async Task<ScheduleReadDTO> GetScheduleById(int id)
        {
            try
            {
                var s = await _scheduleRepository.GetById(id);

                return new ScheduleReadDTO
                {
                    Id = s.Id,
                    Day = s.Day,
                    Period = s.Period,
                    StartTime = s.StartTime,
                    EndTime = s.EndTime,
                    SubjectId = s.SubjectId,
                    SubjectName = s.Subject?.Name ?? "N/A",
                    ClassId = s.ClassId,
                    ClassName = s.Class?.Name ?? "N/A",
                    CreatedAt = s.CreatedAt,
                    IsActive = s.IsActive
                };
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error fetching schedule {id}", ex);
            }
        }

        public async Task<ScheduleReadDTO> CreateSchedule(ScheduleCreateDTO dto)
        {
            try
            {
                var schedule = new Schedule
                {
                    Day = dto.Day,
                    Period = dto.Period,
                    StartTime = dto.StartTime,
                    EndTime = dto.EndTime,
                    SubjectId = dto.SubjectId,
                    ClassId = dto.ClassId,
                    CreatedAt = DateTime.Now,
                    IsActive = true
                };

                var created = await _scheduleRepository.CreateSchedule(schedule);

                return new ScheduleReadDTO
                {
                    Id = created.Id,
                    Day = created.Day,
                    Period = created.Period,
                    StartTime = created.StartTime,
                    EndTime = created.EndTime,
                    SubjectId = created.SubjectId,
                    ClassId = created.ClassId,
                    CreatedAt = created.CreatedAt,
                    IsActive = created.IsActive
                };
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error creating schedule", ex);
            }
        }

        public async Task<ScheduleReadDTO> UpdateSchedule(ScheduleUpdateDTO dto)
        {
            try
            {
                var schedule = await _scheduleRepository.GetById(dto.Id);

                schedule.Day = dto.Day;
                schedule.Period = dto.Period;
                schedule.StartTime = dto.StartTime;
                schedule.EndTime = dto.EndTime;
                schedule.SubjectId = dto.SubjectId;
                schedule.ClassId = dto.ClassId;
                schedule.IsActive = dto.IsActive;

                await _scheduleRepository.UpdateSchedule(schedule);

                return new ScheduleReadDTO
                {
                    Id = schedule.Id,
                    Day = schedule.Day,
                    Period = schedule.Period,
                    StartTime = schedule.StartTime,
                    EndTime = schedule.EndTime,
                    SubjectId = schedule.SubjectId,
                    ClassId = schedule.ClassId,
                    CreatedAt = schedule.CreatedAt,
                    IsActive = schedule.IsActive
                };
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error updating schedule {dto.Id}", ex);
            }
        }

        public async Task DeleteSchedule(int id)
        {
            try
            {
                await _scheduleRepository.DeleteSchedule(id);
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error deleting schedule {id}", ex);
            }
        }
    }
}