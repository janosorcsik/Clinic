using System;
using System.Threading.Tasks;
using Clinic.DAL.Repositories;

namespace Clinic.DAL
{
    public interface IUnitOfWork : IDisposable
    {
        #region Repositories
        IUserRepository UserRepository { get; }
        #endregion
        Task SaveAsync();
    }
}
