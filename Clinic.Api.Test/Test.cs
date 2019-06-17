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
    public class Test
    {
        [TestMethod]
        public async Task IsDeleted_flag_and_audit_works_Async()
        {
            using (var context = new ContextFactory().CreateContext())
            {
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

        [TestMethod]
        public async Task Authentication_works_Async()
        {
            IdentityModelEventSource.ShowPII = true;

            const string email = "test@gmail.com";
            const string password = "test";

            using (var context = new ContextFactory().CreateContext())
            {
                using (var unitOfWork = new UnitOfWorkFactory().CreateUnitOfWork(context))
                {
                    var role = Builder<Role>.CreateNew().Build();

                    var user = Builder<User>.CreateNew()
                        .With(x => x.Email = email)
                        .With(x => x.Password = password.HashPassword())
                        .With(x => x.Role = role).Build();

                    await unitOfWork.UserRepository.CreateUserAsync(user).ConfigureAwait(false);

                    await unitOfWork.SaveAsync().ConfigureAwait(false);

                    var config = Options.Create(new AppConfig() { SecretCode = "nagyon titkos kód" });

                    var userService = new UserService(context, new UnitOfWorkFactory(), config);

                    var token = await userService.AuthenticateAsync(email, password).ConfigureAwait(false);

                    Assert.IsFalse(string.IsNullOrWhiteSpace(token));
                }
            }
        }
    }
}
