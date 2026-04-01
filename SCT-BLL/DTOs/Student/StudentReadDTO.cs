namespace SCT_BLL.DTOs.Student
{
    public class StudentReadDTO
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;
        public string RollNumber { get; set; } = null!;

        public int ClassId { get; set; }
        public string? ClassName { get; set; }

        public int DepartmentId { get; set; }
        public string? DepartmentName { get; set; }

        public int Attendance { get; set; }

        public string Email { get; set; } = null!;
        public string? Phone { get; set; }

        public string? Marksheet10Path { get; set; }
        public string? Marksheet12Path { get; set; }
        public string? TransferCertificatePath { get; set; }

        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
    }
}
