using System.ComponentModel.DataAnnotations;
namespace SCT_BLL.DTOs.Department
{
    public class DepartmentCreateDTO
    {
        [Required(ErrorMessage = "Department Name is required")]
        [StringLength(100)]
        public string Name { get; set; } = null!;

        [StringLength(20)]
        public string? Code { get; set; }
    }
}
