using System.ComponentModel.DataAnnotations;

namespace SCT_BLL.DTOs.Subject
{
    public class SubjectUpdateDTO
    {
        [Required]
        public int Id { get; set; }

        [Required, StringLength(100, MinimumLength = 3)]
        public string Name { get; set; } = null!;

        [Required, StringLength(20, MinimumLength = 3)]
        public string Code { get; set; } = null!;

        [Required]
        public int TeacherId { get; set; }

        [Required]
        public int ClassId { get; set; }

        [Required, StringLength(50)]
        public string Type { get; set; } = null!;

        public bool IsActive { get; set; }
    }
}
