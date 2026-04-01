using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SCT_DAL.Models
{
    public class Teacher
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = null!;

        [Required, StringLength(255, MinimumLength = 6)]
        public string PasswordHash { get; set; } = null!;

        [Required, StringLength(20)]
        public string EmployeeId { get; set; } = null!;

        [Required, StringLength(50)]
        public string Department { get; set; } = null!;

        [Required, EmailAddress]
        public string Email { get; set; } = null!;

        [Phone]
        public string? Phone { get; set; }

        [StringLength(255)]
        public string? Marksheet10Path { get; set; }

        [StringLength(255)]
        public string? Marksheet12Path { get; set; }

        [StringLength(255)]
        public string? DegreeCertificatePath { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;

        [Required]
        public int HodId { get; set; }
        public Hod Hod { get; set; } = null!;

        // Navigation
        public ICollection<Class>? Classes { get; set; }
        public ICollection<Subject>? Subjects { get; set; }
        public ICollection<TeacherAttendance>? TeacherAttendances { get; set; }
    }
}