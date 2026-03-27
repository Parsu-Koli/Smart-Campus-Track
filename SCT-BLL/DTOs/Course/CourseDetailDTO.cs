namespace SCT_BLL.DTOs.Course
{
    public class CourseDetailDTO
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Code { get; set; }
        public int Credits { get; set; }
        public int DurationInHours { get; set; }
        public string? Description { get; set; }

        public string? DepartmentName { get; set; }
        public string? HodName { get; set; }

        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
    }
}
