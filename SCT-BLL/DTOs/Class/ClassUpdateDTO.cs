namespace SCT_BLL.DTOs.Class
{
    public class ClassUpdateDTO
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Semester { get; set; }
        public int StudentsCount { get; set; }

        public int DepartmentId { get; set; }
        public int CourseId { get; set; }

        public bool IsActive { get; set; }
    }
}