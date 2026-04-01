using System.ComponentModel.DataAnnotations;
namespace SCT_BLL.DTOs.Schedule
{
    public class ScheduleUpdateDTO
    {
        [Required]
        public int Id { get; set; }

        [Required, StringLength(20)]
        public string Day { get; set; } = null!;

        [Required, StringLength(5)]
        public string Period { get; set; } = null!;

        [Required]
        public TimeSpan StartTime { get; set; }

        [Required]
        public TimeSpan EndTime { get; set; }

        [Required]
        public int SubjectId { get; set; }

        [Required]
        public int ClassId { get; set; }

        public bool IsActive { get; set; }
    }
}
