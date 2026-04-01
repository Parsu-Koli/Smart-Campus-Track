using System.ComponentModel.DataAnnotations;
namespace SCT_BLL.DTOs.StudentAttendance
{
    public class AttendanceUpdateDTO
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        public int ClassId { get; set; }

        [Required]
        public int SubjectId { get; set; }

        [Required]
        public DateTime Date { get; set; }

        public string? Period { get; set; }

        [Required]
        public string Status { get; set; } = null!;
    }

}
