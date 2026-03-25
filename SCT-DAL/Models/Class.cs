using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SCT_DAL.Models
{
    public class Class
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100, MinimumLength = 1)]
        public string Name { get; set; } = null!;

        [Required]
        public int DepartmentId { get; set; }
        public Department Department { get; set; } = null!;

        [Required, StringLength(20)]
        public string Semester { get; set; } = null!;

        [Range(0, 500)]
        public int StudentsCount { get; set; }

        [Required]
        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;

        // Navigation
        [JsonIgnore]
        public ICollection<Student>? Students { get; set; }
        [JsonIgnore]
        public ICollection<Teacher>? Teachers { get; set; }
        [JsonIgnore]
        public ICollection<Subject>? Subjects { get; set; }
        [JsonIgnore]
        public ICollection<Schedule>? Schedules { get; set; }
        [JsonIgnore]
        public ICollection<TeacherAttendance>? TeacherAttendances { get; set; }
    }
}