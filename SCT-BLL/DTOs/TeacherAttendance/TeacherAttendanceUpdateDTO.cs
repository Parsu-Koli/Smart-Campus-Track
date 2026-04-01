using System.ComponentModel.DataAnnotations;
namespace SCT_BLL.DTOs.TeacherAttendance
{
    public class TeacherAttendanceUpdateDTO
    {
        [Required] public int Id { get; set; }
        [Required] public int TeacherId { get; set; }
        [Required] public int ClassId { get; set; }
        public int ScheduleId { get; set; }
        [Required][DataType(DataType.Date)] public DateTime Date { get; set; }
        [Required][DataType(DataType.DateTime)] public DateTime CheckInTime { get; set; }
        [DataType(DataType.DateTime)] public DateTime? CheckOutTime { get; set; }
     
        public bool IsActive { get; set; } = true;
    }
}
