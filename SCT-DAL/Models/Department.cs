using System.ComponentModel.DataAnnotations;

namespace SCT_DAL.Models
{
    public class Department
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Department Name is required")]
        [StringLength(100)]
        public string Name { get; set; } = null!;

        [StringLength(20)]
        public string? Code { get; set; }  // e.g., "CSE", "IT"

        public bool IsActive { get; set; } = true;

        // Navigation
        public ICollection<Hod>? Hods { get; set; }
        public ICollection<Course>? Courses { get; set; }
        public ICollection<Class>? Classes { get; set; }
    }
}