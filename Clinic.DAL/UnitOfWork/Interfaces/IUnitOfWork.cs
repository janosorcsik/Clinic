using System;
using System.Threading.Tasks;
using Clinic.DAL.Repositories;

namespace Clinic.DAL.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        #region Repositories
        IUserRepository UserRepository { get; }
        IPatientRepository PatientRepository { get; }
        #endregion
        Task SaveAsync();
    }
}
