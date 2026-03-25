using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SCT_DAL.Models
{
    public class Hod
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100, MinimumLength = 3)]
        public string FullName { get; set; } = null!;

        [Required, EmailAddress]
        public string Email { get; set; } = null!;

        [Required, StringLength(50, MinimumLength = 3)]
        public string Username { get; set; } = null!;

        [Required, StringLength(255, MinimumLength = 6)]
        public string PasswordHash { get; set; } = null!;

        [Phone]
        public string? PhoneNumber { get; set; }

        [Required]
        public int DepartmentId { get; set; }
        public Department Department { get; set; } = null!;

        [Required, StringLength(20)]
        public string Role { get; set; } = "HOD";

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;

        // Navigation
        public ICollection<Course>? Courses { get; set; }
    }
}