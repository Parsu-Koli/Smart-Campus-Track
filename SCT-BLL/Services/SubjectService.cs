using SCT_BLL.DTOs.Subject;
using SCT_BLL.Interfaces;
using SCT_DAL.Models;
using SCT_DAL.Repository.Interface;
namespace SCT_BLL.Services
{
    public class SubjectService : ISubjectService
    {
        private readonly ISubjectRepository _subjectRepository;

        public SubjectService(ISubjectRepository subjectRepository)
        {
            _subjectRepository = subjectRepository ?? throw new ArgumentNullException(nameof(subjectRepository));
        }

        public async Task<IEnumerable<SubjectListDTO>> GetAllSubjectsAsync()
        {
            var subjects = await _subjectRepository.AllSubject();

            return subjects.Select(s => new SubjectListDTO
            {
                Id = s.Id,
                Name = s.Name,
                Code = s.Code,
                Type = s.Type,
                TeacherName = s.Teacher?.Name ?? "N/A",
                ClassName = s.Class?.Name ?? "N/A",
                IsActive = s.IsActive
            }).ToList();
        }

        public async Task<SubjectReadDTO> GetSubjectByIdAsync(int id)
        {
            var subject = await _subjectRepository.GetById(id);

            return new SubjectReadDTO
            {
                Id = subject.Id,
                Name = subject.Name,
                Code = subject.Code,
                TeacherId = subject.TeacherId,
                TeacherName = subject.Teacher?.Name ?? "N/A",
                ClassId = subject.ClassId,
                ClassName = subject.Class?.Name ?? "N/A",
                Type = subject.Type,
                CreatedAt = subject.CreatedAt,
                IsActive = subject.IsActive
            };
        }

        public async Task<SubjectReadDTO> CreateSubjectAsync(SubjectCreateDTO dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            var subject = new Subject
            {
                Name = dto.Name,
                Code = dto.Code,
                TeacherId = dto.TeacherId,
                ClassId = dto.ClassId,
                Type = dto.Type,
                CreatedAt = DateTime.Now,
                IsActive = true
            };

            var created = await _subjectRepository.AddSubjectAsync(subject);

            return new SubjectReadDTO
            {
                Id = created.Id,
                Name = created.Name,
                Code = created.Code,
                TeacherId = created.TeacherId,
                TeacherName = created.Teacher?.Name ?? "N/A",
                ClassId = created.ClassId,
                ClassName = created.Class?.Name ?? "N/A",
                Type = created.Type,
                CreatedAt = created.CreatedAt,
                IsActive = created.IsActive
            };
        }

        public async Task<SubjectReadDTO> UpdateSubjectAsync(SubjectUpdateDTO dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            var existing = await _subjectRepository.GetById(dto.Id);

            existing.Name = dto.Name;
            existing.Code = dto.Code;
            existing.TeacherId = dto.TeacherId;
            existing.ClassId = dto.ClassId;
            existing.Type = dto.Type;
            existing.IsActive = dto.IsActive;

            await _subjectRepository.UpdateSubject(existing);

            return new SubjectReadDTO
            {
                Id = existing.Id,
                Name = existing.Name,
                Code = existing.Code,
                TeacherId = existing.TeacherId,
                TeacherName = existing.Teacher?.Name ?? "N/A",
                ClassId = existing.ClassId,
                ClassName = existing.Class?.Name ?? "N/A",
                Type = existing.Type,
                CreatedAt = existing.CreatedAt,
                IsActive = existing.IsActive
            };
        }

        public async Task DeleteSubjectAsync(int id)
        {
            var existing = await _subjectRepository.GetById(id);
            if (existing == null)
                throw new KeyNotFoundException("Subject not found");

            await _subjectRepository.DeleteSubject(id);
        }
    }
}