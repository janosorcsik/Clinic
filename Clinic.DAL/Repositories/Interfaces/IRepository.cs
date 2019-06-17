using System.Threading.Tasks;
using Clinic.DB.Entitities.Base.Interfaces;

namespace Clinic.DAL.Repositories
{
    public interface IRepository<in T>
        where T : class, IEntity
    {
        Task CreateAsync(T entity);
        Task DeleteAsync(long id);
        void Update(T entity);
    }
}
