namespace SCT_BLL.DTOs.StudentAttendance
{
    public class AttendanceReadDTO
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; } = null!;
        public int ClassId { get; set; }
        public string ClassName { get; set; } = null!;
        public int SubjectId { get; set; }
        public string SubjectName { get; set; } = null!;
        public DateTime Date { get; set; }
        public string? Period { get; set; }
        public string Status { get; set; } = null!;
    }
}
