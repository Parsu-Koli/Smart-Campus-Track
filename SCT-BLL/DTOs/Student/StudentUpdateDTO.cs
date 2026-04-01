using Microsoft.AspNetCore.Http;

namespace SCT_BLL.DTOs.Student
{
    public class StudentUpdateDTO
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;
        public string RollNumber { get; set; } = null!;
        public int ClassId { get; set; }
        public int DepartmentId { get; set; }
        public int Attendance { get; set; }
        public string Email { get; set; } = null!;
        public string? Phone { get; set; }

        public IFormFile? Marksheet10 { get; set; }
        public IFormFile? Marksheet12 { get; set; }
        public IFormFile? TransferCertificate { get; set; }

        public bool IsActive { get; set; }
    }
}
