using System.ComponentModel.DataAnnotations;
namespace SCT_BLL.DTOs.StudentAttendance
{
    public class AttendanceCreateDTO
    {
        [Required]
        public int StudentId { get; set; }

        [Required]
        public int ClassId { get; set; }

        [Required]
        public int SubjectId { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [StringLength(10)]
        public string? Period { get; set; }

        public int ScheduleId { get; set; }

        [Required]
        public string Status { get; set; } = null!; // Present, Absent, Leave
    }
}
