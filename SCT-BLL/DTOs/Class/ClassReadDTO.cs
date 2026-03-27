namespace SCT_BLL.DTOs.Class
{
    public class ClassReadDTO
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Semester { get; set; }
        public int StudentsCount { get; set; }

        public string? DepartmentName { get; set; }
        public string? CourseName { get; set; }

        public bool IsActive { get; set; }
    }
}