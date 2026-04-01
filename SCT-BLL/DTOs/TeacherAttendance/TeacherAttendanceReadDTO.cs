namespace SCT_BLL.DTOs.TeacherAttendance
{
    public class TeacherAttendanceReadDTO
    {
        public int Id { get; set; }
        public int TeacherId { get; set; }
        public string TeacherName { get; set; } = null!;
        public int ClassId { get; set; }
        public int ScheduleId { get; set; }  
        public string ClassName { get; set; } = null!;
        public DateTime Date { get; set; }
        public DateTime CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public double? TotalHours { get; set; }
        public bool IsActive { get; set; }
    }
}
