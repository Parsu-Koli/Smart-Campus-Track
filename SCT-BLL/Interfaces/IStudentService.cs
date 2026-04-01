using SCT_BLL.DTOs.Student;

namespace SCT_BLL.Interfaces
{
    public interface IStudentService
    {
        IEnumerable<StudentListDTO> GetAllStudents();

        StudentReadDTO GetStudentById(int id);

        void CreateStudent(StudentCreateDTO studentDto);

        void UpdateStudent(StudentUpdateDTO studentDto);

        void DeleteStudent(int id);
    }
}