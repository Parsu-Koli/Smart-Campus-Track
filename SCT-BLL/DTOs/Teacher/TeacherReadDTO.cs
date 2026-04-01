namespace SCT_BLL.DTOs.Teacher
{
    public class TeacherReadDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string EmployeeId { get; set; } = null!;
        public string Department { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Phone { get; set; }
        public string? Marksheet10Path { get; set; }
        public string? Marksheet12Path { get; set; }
        public string? DegreeCertificatePath { get; set; }
        public int HodId { get; set; }
        public string HodName { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
    }
}
