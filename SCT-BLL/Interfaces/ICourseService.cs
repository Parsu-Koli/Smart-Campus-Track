using SCT_BLL.DTOs.Course;

namespace SCT_BLL.Interfaces
{
    public interface ICourseService
    {
        IEnumerable<CourseReadDTO> GetAll();
        CourseDetailDTO GetCourseDetail(int id);
        void Add(CourseCreateDTO courseCreateDTO);
        void Update(CourseUpdateDTO courseUpdateDTO);
        void Delete(int id);
    }
}
