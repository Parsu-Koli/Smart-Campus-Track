namespace SCT_BLL.DTOs.Subject
{
    public class SubjectListDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Code { get; set; } = null!;
        public string Type { get; set; } = null!;
        public string TeacherName { get; set; } = null!;
        public string ClassName { get; set; } = null!;
        public bool IsActive { get; set; }
    }
}
