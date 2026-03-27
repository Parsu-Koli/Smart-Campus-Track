
using SCT_BLL.DTOs.Class;

namespace SCT_BLL.Interfaces
{
    public interface IClassService
    {
        IEnumerable<ClassReadDTO> GetClasses();
        ClassDetailDTO GetByID(int id);
        void CreateClass(ClassCreateDTO dto);
        void UpdateClass(ClassUpdateDTO dto);
        void DeleteClass(int id);
    }
}
