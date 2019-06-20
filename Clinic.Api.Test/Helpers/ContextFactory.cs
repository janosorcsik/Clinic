using System;
using System.Data.Common;
using Clinic.DB;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace Clinic.Api.Test.Helpers
{
    public class ContextFactory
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

        public void Dispose()
        {
            if (_connection != null)
            {
                _connection.Dispose();
                _connection = null;
            }
        }
    }
}
