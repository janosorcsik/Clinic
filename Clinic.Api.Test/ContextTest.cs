using System.Linq;
using System.Threading.Tasks;
using Clinic.Api.Models;
using Clinic.Api.Services;
using Clinic.Api.Test.Helpers;
using Clinic.Core;
using Clinic.Core.Constants;
using Clinic.DAL.UnitOfWork;
using Clinic.DB.Entitities;
using FizzWare.NBuilder;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Clinic.Api.Test
{
    [TestClass]
    public class ContextTest
    {
        [TestMethod]
        public async Task IsDeleted_flag_and_audit_works_Async()
        {
            using (var factory = new ContextFactory())
            using (var context = factory.CreateContext())
            using (var unitOfWork = new UnitOfWorkFactory().CreateUnitOfWork(context))
            {
                var user = Builder<User>.CreateNew().Build();

                await unitOfWork.UserRepository.CreateUserAsync(user).ConfigureAwait(false);

                await unitOfWork.SaveAsync().ConfigureAwait(false);

                var savedUser = await context.Users.FindAsync(user.Id).ConfigureAwait(false);

                Assert.AreEqual(user.Email, savedUser.Email);
                Assert.AreEqual(user.UserName, savedUser.UserName);
                Assert.AreEqual(user.Password, savedUser.Password);
                Assert.AreEqual(user.PhoneNumber, savedUser.PhoneNumber);
                Assert.AreEqual(user.Picture, savedUser.Picture);

                var valueAfterAdd = (bool)context.Entry(user).Property(ShadowProperty.IsDeleted).CurrentValue;

                Assert.IsFalse(valueAfterAdd);

                await unitOfWork.UserRepository.DeleteUserAsync(user.Id).ConfigureAwait(false);

                await unitOfWork.SaveAsync().ConfigureAwait(false);

                var valueAfterDelete = (bool)context.Entry(user).Property(ShadowProperty.IsDeleted).CurrentValue;

                Assert.IsTrue(valueAfterDelete);

                var auditCounts = context.Audits.Count();

                Assert.AreEqual(2, auditCounts);
            }
        }
    }
}
