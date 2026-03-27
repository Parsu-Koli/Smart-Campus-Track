namespace SCT_BLL.DTOs.Class
{
    public class ClassCreateDTO
    {
        public string? Name { get; set; }
        public string? Semester { get; set; }
        public int StudentsCount { get; set; }

        public int DepartmentId { get; set; }
        public int CourseId { get; set; }
    }
}