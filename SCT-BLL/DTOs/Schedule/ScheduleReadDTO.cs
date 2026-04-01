namespace SCT_BLL.DTOs.Schedule
{
    public class ScheduleReadDTO
    {
        public int Id { get; set; }
        public string Day { get; set; } = null!;
        public string Period { get; set; } = null!;
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public int SubjectId { get; set; }
        public string SubjectName { get; set; } = null!;
        public int ClassId { get; set; }
        public string ClassName { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
    }
}
