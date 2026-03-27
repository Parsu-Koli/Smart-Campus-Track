using SCT_DAL.Models;

namespace SCT_DAL.Repository.Interface
{
    public interface IClassRepository
    {
        IEnumerable<Class> GetAll();
        Class GetById(int id);
        void CreateClass(Class entity);
        void UpdateClass(Class entity);
        void DeleteClass(int id);
    }
}
