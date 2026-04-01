using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
namespace SCT_BLL.DTOs.Teacher
{
    public class TeacherCreateDTO
    {
        [Required, StringLength(100)]
        public string Name { get; set; } = null!;

        [Required, StringLength(255, MinimumLength = 6)]
        public string Password { get; set; } = null!; 

        [Required, StringLength(20)]
        public string EmployeeId { get; set; } = null!;

        [Required, StringLength(50)]
        public string Department { get; set; } = null!;

        [Required, EmailAddress]
        public string Email { get; set; } = null!;

        [Phone]
        public string? Phone { get; set; }

        // File uploads
        public IFormFile? Marksheet10 { get; set; }
        public IFormFile? Marksheet12 { get; set; }
        public IFormFile? DegreeCertificate { get; set; }

        [Required]
        public int HodId { get; set; } // HOD creating the teacher
    }
}
