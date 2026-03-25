using System;
using System.ComponentModel.DataAnnotations;

namespace SCT_DAL.Models
{
    public class Schedule
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(20)]
        public string Day { get; set; } = null!;

        [Required, StringLength(5)]
        public string Period { get; set; } = null!;

        [Required]
        public TimeSpan StartTime { get; set; }
        [Required]
        public TimeSpan EndTime { get; set; }

        [Required]
        public int SubjectId { get; set; }
        public Subject Subject { get; set; } = null!;

        [Required]
        public int ClassId { get; set; }
        public Class Class { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
    }
}