using System;
using System.Threading.Tasks;
using Clinic.DAL.Repositories;
using Clinic.DB;

namespace Clinic.DAL.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ClinicContext _context;

        public UnitOfWork(ClinicContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task SaveAsync() => await _context.SaveChangesAsync().ConfigureAwait(false);

        #region Repositories
        private IUserRepository _userRepository;
        public IUserRepository UserRepository => _userRepository ?? (_userRepository = new UserRepository(_context));

        private IPatientRepository _patientRepository;
        public IPatientRepository PatientRepository => _patientRepository ?? (_patientRepository = new PatientRepository(_context));
        #endregion

        #region IDisposable
        private bool _disposed;

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed && disposing)
            {
                _context?.Dispose();
            }

            _disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        #endregion
    }
}