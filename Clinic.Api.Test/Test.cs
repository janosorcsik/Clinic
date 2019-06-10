using System.Linq;
using Clinic.Api.Test.Helpers;
using Clinic.Core.Constants;
using Clinic.DB;
using Clinic.DB.Entitities;
using FizzWare.NBuilder;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Clinic.Api.Test
{
    [TestClass]
    public class Test
    {
        private ClinicContext context;

        [TestInitialize]
        public void Initialize() => context = ConnectionFactory.CreateTestContext();

        [TestMethod]
        public void IsDeleted_flag_and_audit_works()
        {
            var user = Builder<User>.CreateNew().Build();

            context.Users.Add(user);
            context.SaveChanges();

            var savedUser = context.Users.Find(user.Id);

            Assert.AreEqual(user.Email, savedUser.Email);
            Assert.AreEqual(user.UserName, savedUser.UserName);
            Assert.AreEqual(user.Password, savedUser.Password);
            Assert.AreEqual(user.PhoneNumber, savedUser.PhoneNumber);
            Assert.AreEqual(user.Picture, savedUser.Picture);

            var valueAfterAdd = (bool)context.Entry(user).Property(ShadowProperty.IsDeleted).CurrentValue;

            Assert.IsFalse(valueAfterAdd);

            context.Users.Remove(user);
            context.SaveChanges();

            var valueAfterDelete = (bool)context.Entry(user).Property(ShadowProperty.IsDeleted).CurrentValue;

            Assert.IsTrue(valueAfterDelete);

            var auditCounts = context.Audits.Count();

            Assert.AreEqual(2, auditCounts);
        }

        [TestCleanup]
        public void Cleanup() => context?.Dispose();
    }
}
