namespace SCT_BLL.DTOs.HOD
{
    public class HodDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Username { get; set; } = null!;
        public string? PhoneNumber { get; set; }
        public int DepartmentId { get; set; }
        public string Role { get; set; } = null!;
        public bool IsActive { get; set; }
    }
}