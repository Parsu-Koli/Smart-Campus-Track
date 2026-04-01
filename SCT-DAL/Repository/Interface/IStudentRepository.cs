using SCT_DAL.Models;
namespace SCT_DAL.Repository.Interface
{
    public interface IStudentRepository
    {
        IEnumerable<Student> AllStudents();
        Student GetByID(int id);
        void AddStudent(Student student);
        void UpdateStudent(Student student);
        void DeleteStudent(int id);
    }
}
