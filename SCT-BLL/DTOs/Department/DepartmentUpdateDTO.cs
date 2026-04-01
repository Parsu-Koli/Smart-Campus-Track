using System.ComponentModel.DataAnnotations;
namespace SCT_BLL.DTOs.Department
{
    public class DepartmentUpdateDTO
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "Department Name is required")]
        [StringLength(100)]
        public string Name { get; set; } = null!;

        [StringLength(20)]
        public string? Code { get; set; }

        public bool IsActive { get; set; }
    }
}
