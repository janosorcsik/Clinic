using Clinic.DB.Entitities.Base.Interfaces;

namespace Clinic.DAL.Repositories
{
    public interface IRepository<in T>
        where T : class, IEntity
    {
        void Create(T entity);
        void Delete(long id);
        void Update(T entity);
    }
}
