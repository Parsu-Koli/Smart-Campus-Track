using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SCT_DAL.Models
{
    public class Course
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100, MinimumLength = 3)]
        public string Name { get; set; } = null!;

        [Required, StringLength(20, MinimumLength = 3)]
        public string Code { get; set; } = null!;

        [Required, Range(1, 10)]
        public int Credits { get; set; }

        [Required, Range(1, 500)]
        public int DurationInHours { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        public int DepartmentId { get; set; }
        public Department Department { get; set; } = null!;

        [Required]
        public int HodId { get; set; }
        public Hod Hod { get; set; } = null!; // Navigation

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;

        // Navigation
        public ICollection<Class>? Classes { get; set; }
    }
}