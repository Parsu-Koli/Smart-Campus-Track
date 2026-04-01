using System;
using System.ComponentModel.DataAnnotations;

namespace SCT_DAL.Models
{
    public class Attendance
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;

        [Required]
        public int ClassId { get; set; }
        public Class Class { get; set; } = null!;

        [Required]
        public int ScheduleId { get; set; }
        public Schedule? Schedule { get; set; }

        [Required]
        public int SubjectId { get; set; }
        public Subject Subject { get; set; } = null!;

        [Required]
        public DateTime Date { get; set; }

        [StringLength(10)]
        public string? Period { get; set; }

        [Required, StringLength(10)]
        public string Status { get; set; } = null!; // Present, Absent, Leave
    }
}