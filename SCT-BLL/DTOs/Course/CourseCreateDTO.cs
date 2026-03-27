namespace SCT_BLL.DTOs.Course
{
    public class CourseCreateDTO
    {
        public string? Name { get; set; }
        public string? Code { get; set; }
        public int Credits { get; set; }
        public int DurationInHours { get; set; }
        public string? Description { get; set; }
        public int DepartmentId { get; set; }
        public int HodId { get; set; }
    }
}
