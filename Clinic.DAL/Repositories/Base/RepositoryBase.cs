using Clinic.DB;
using Clinic.DB.Entitities.Base.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Clinic.DAL.Repositories
{
    public abstract class RepositoryBase<T> : IRepository<T>
        where T : class, IEntity
    {
        private DbSet<T> DbSet => Context.Set<T>();

        protected ClinicContext Context { get; }

        protected RepositoryBase(ClinicContext context) => Context = context;

        public void Create(T entity) => DbSet.Add(entity);

        public void Delete(long id)
        {
            var entity = DbSet.Find(id);
            DbSet.Remove(entity);
        }

        public void Update(T entity) => DbSet.Update(entity);
    }
}
