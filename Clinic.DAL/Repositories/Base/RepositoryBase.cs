using System.Threading.Tasks;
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

        public Task CreateAsync(T entity) => DbSet.AddAsync(entity).AsTask();

        public async Task DeleteAsync(long id)
        {
            var entity = await DbSet.FindAsync(id).ConfigureAwait(false);
            DbSet.Remove(entity);
        }

        public void Update(T entity)
        {
            var entry = Context.Entry(entity);

            if (entry.State == EntityState.Detached)
            {
                DbSet.Attach(entity);
            }

            entry.State = EntityState.Modified;
        }
    }
}