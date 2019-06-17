using Clinic.DB;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace Clinic.Api.Test.Helpers
{
    public static class ConnectionFactory
    {
        public static ClinicContext CreateTestContext()
        {
            var httpContext = Substitute.For<IHttpContextAccessor>();

            var options = new DbContextOptionsBuilder<ClinicContext>().UseInMemoryDatabase(databaseName: "TestDatabase").Options;

            var context = new ClinicContext(options, httpContext);

            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();

            return context;
        }
    }
}
