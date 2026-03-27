namespace SCT_BLL.DTOs.HOD
{
    public class UpdateHodDto
    {
        public string FullName { get; set; } = null!;
        public string? PhoneNumber { get; set; }
        public bool IsActive { get; set; }
    }
}
