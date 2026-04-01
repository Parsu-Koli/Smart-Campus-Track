using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
namespace SCT_BLL.DTOs.Teacher
{
    public class TeacherUpdateDTO
    {
        [Required]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = null!;

        [Required, StringLength(20)]
        public string EmployeeId { get; set; } = null!;

        [Required, StringLength(50)]
        public string Department { get; set; } = null!;

        [Required, EmailAddress]
        public string Email { get; set; } = null!;

        [Phone]
        public string? Phone { get; set; }

        // File uploads (optional replace)
        public IFormFile? Marksheet10 { get; set; }
        public IFormFile? Marksheet12 { get; set; }
        public IFormFile? DegreeCertificate { get; set; }

        public bool IsActive { get; set; }
    }
}
