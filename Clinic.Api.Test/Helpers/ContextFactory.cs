using System;
using System.Data.Common;
using Clinic.DB;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace Clinic.Api.Test.Helpers
{
    public class ContextFactory : IDisposable
    {
        private DbConnection _connection;

        private DbContextOptions<ClinicContext> CreateOptions() => new DbContextOptionsBuilder<ClinicContext>()
               .UseSqlite(_connection).Options;

        public ClinicContext CreateContext()
        {
            var httpContext = Substitute.For<IHttpContextAccessor>();

            if (_connection == null)
            {
                _connection = new SqliteConnection("DataSource=:memory:");
                _connection.Open();

                var options = CreateOptions();
                using (var context = new ClinicContext(options, httpContext))
                {
                    context.Database.EnsureCreated();
                }
            }

            return new ClinicContext(CreateOptions(), httpContext);
        }

        #region IDisposable
        private bool _disposed;

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed && disposing)
            {
                _connection?.Dispose();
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
