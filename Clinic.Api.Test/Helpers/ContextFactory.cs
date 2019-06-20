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

        public ClinicContext CreateContext()
        {
            var httpContext = Substitute.For<IHttpContextAccessor>();

            _connection = new SqliteConnection("datasource =:memory");

            var optionsBuilder = new DbContextOptionsBuilder<ClinicContext>();
            optionsBuilder.UseSqlite(_connection);

            var context = new ClinicContext(optionsBuilder.Options, httpContext);

            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();

            return context;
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
