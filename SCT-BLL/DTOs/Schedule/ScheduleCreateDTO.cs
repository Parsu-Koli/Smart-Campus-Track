using System.ComponentModel.DataAnnotations;
namespace SCT_BLL.DTOs.Schedule
{
    public class ScheduleCreateDTO
    {
        [Required]
        public string Day { get; set; } = null!;

        [Required]
        public string Period { get; set; } = null!;

        [Required]
        public TimeSpan StartTime { get; set; }

        [Required]
        public TimeSpan EndTime { get; set; }

        [Required]
        public int SubjectId { get; set; }

        [Required]
        public int ClassId { get; set; }
    }
}
