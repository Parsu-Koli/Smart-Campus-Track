using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SCT_DAL.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = null!;

        [Required, StringLength(20)]
        public string RollNumber { get; set; } = null!;

        [Required]
        public int ClassId { get; set; }
        [JsonIgnore]
        public Class Class { get; set; } = null!;

        [Required]
        public int DepartmentId { get; set; }
        public Department? Department { get; set; }

        [Range(0, 100)]
        public int Attendance { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; } = null!;

        [Phone]
        public string? Phone { get; set; }

        [StringLength(255)]
        public string? Marksheet10Path { get; set; }

        [StringLength(255)]
        public string? Marksheet12Path { get; set; }

        [StringLength(255)]
        public string? TransferCertificatePath { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;

        // Navigation
        public ICollection<Attendance>? Attendances { get; set; }
    }
}