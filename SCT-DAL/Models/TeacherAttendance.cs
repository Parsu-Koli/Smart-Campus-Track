using System.ComponentModel.DataAnnotations;

namespace SCT_DAL.Models
{
    public class TeacherAttendance
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Teacher is required")]
        public int TeacherId { get; set; }
        public Teacher Teacher { get; set; } = null!;

        [Required(ErrorMessage = "Class is required")]
        public int ClassId { get; set; }
        public Class Class { get; set; } = null!;

        [Required]
        public int ScheduleId { get; set; }
        public Schedule Schedule { get; set; } = null!;

        [Required(ErrorMessage = "Date is required")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Required(ErrorMessage = "Check-in time is required")]
        [DataType(DataType.DateTime)]
        public DateTime CheckInTime { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? CheckOutTime { get; set; }

        [Range(0, 24, ErrorMessage = "Total hours must be between 0 and 24")]
        public double? TotalHours { get; set; }

        public bool IsActive { get; set; } = true;

        // 🔥 Custom Validation Logic
        public bool IsValidCheckOut()
        {
            if (CheckOutTime.HasValue)
            {
                return CheckOutTime > CheckInTime;
            }
            return true;
        }
    }
}