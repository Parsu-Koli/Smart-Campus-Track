using SCT_BLL.DTOs.Course;
using SCT_BLL.Interfaces;
using SCT_DAL.Models;
using SCT_DAL.Repository.Interface;

namespace SCT_BLL.Services
{
    public class CourseService(ICourseRepository repo) : ICourseService
    {
        private readonly ICourseRepository _repo = repo;

        public IEnumerable<CourseReadDTO> GetAll()
        {
            try
            {
                var courses = _repo.GetAll();

                return courses.Select(c => new CourseReadDTO
                {
                    Id = c.Id,
                    Name = c.Name,
                    Code = c.Code,
                    Credits = c.Credits,
                    DurationInHours = c.DurationInHours,
                    DepartmentName = c.Department?.Name,
                    HodName = c.Hod?.FullName,
                    IsActive = c.IsActive
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error while fetching courses", ex);
            }
        }

        public CourseDetailDTO GetCourseDetail(int id)
        {
            try
            {
                var course = _repo.GetById(id);

                if (course == null)
                    throw new Exception("Course not found");

                return new CourseDetailDTO
                {
                    Id = course.Id,
                    Name = course.Name,
                    Code = course.Code,
                    Credits = course.Credits,
                    DurationInHours = course.DurationInHours,
                    Description = course.Description,
                    DepartmentName = course.Department?.Name,
                    HodName = course.Hod?.FullName,
                    CreatedAt = course.CreatedAt,
                    IsActive = course.IsActive
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error while fetching course with ID {id}", ex);
            }
        }

        public void Add(CourseCreateDTO dto)
        {
            try
            {
                ArgumentNullException.ThrowIfNull(dto);

                if (string.IsNullOrWhiteSpace(dto.Name))
                    throw new Exception("Course Name is required");

                var course = new Course
                {
                    Name = dto.Name,
                    Code = dto.Code!,
                    Credits = dto.Credits,
                    DurationInHours = dto.DurationInHours,
                    Description = dto.Description,
                    DepartmentId = dto.DepartmentId,
                    HodId = dto.HodId,
                    CreatedAt = DateTime.Now,
                    IsActive = true
                };

                _repo.Add(course);
            }
            catch (Exception ex)
            {
                throw new Exception("Error while adding course", ex);
            }
        }

        public void Update(CourseUpdateDTO dto)
        {
            try
            {
                ArgumentNullException.ThrowIfNull(dto);

                var existingCourse = _repo.GetById(dto.Id) ?? throw new Exception("Course not found");
                existingCourse.Name = dto.Name!;
                existingCourse.Code = dto.Code!;
                existingCourse.Credits = dto.Credits;
                existingCourse.DurationInHours = dto.DurationInHours;
                existingCourse.Description = dto.Description;
                existingCourse.DepartmentId = dto.DepartmentId;
                existingCourse.HodId = dto.HodId;
                existingCourse.IsActive = dto.IsActive;

                _repo.Update(existingCourse);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error while updating course with ID {dto.Id}", ex);
            }
        }

        public void Delete(int id)
        {
            try
            {
                var course = _repo.GetById(id);

                if (course == null)
                    throw new Exception("Course not found");

                _repo.Delete(id);
            }
            catch (Exception ex)
            {
                throw new Exception($"Invalid Course ID {id} Please Enter Valid ID", ex);
            }
        }
    }
}