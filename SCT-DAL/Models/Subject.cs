using System;
using System.ComponentModel.DataAnnotations;

namespace SCT_DAL.Models
{
    public class Subject
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100, MinimumLength = 3)]
        public string Name { get; set; } = null!;

        [Required, StringLength(20, MinimumLength = 3)]
        public string Code { get; set; } = null!;

        [Required]
        public int TeacherId { get; set; }
        public Teacher Teacher { get; set; } = null!;

        [Required]
        public int ClassId { get; set; }
        public Class Class { get; set; } = null!;

        [Required, StringLength(50)]
        public string Type { get; set; } = null!; // Theory, Lab, etc.

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;

        // Navigation
        public ICollection<Schedule>? Schedules { get; set; }
        public ICollection<Attendance>? Attendances { get; set; }
    }
}