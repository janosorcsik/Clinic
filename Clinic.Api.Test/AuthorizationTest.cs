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
    public class AuthorizationTest
    {
        private const string Email = "test@gmail.com";
        private const string Password = "test";

        private readonly IOptions<AppConfig> config = Options.Create(new AppConfig() { SecretCode = "nagyon titkos kód" });

        [TestMethod]
        public async Task User_Is_Valid_Should_Token_Async()
        {
            using (var factory = new ContextFactory())
            using (var context = factory.CreateContext())
            using (var uow = new UnitOfWorkFactory().CreateUnitOfWork(context))
            {
                var role = Builder<Role>.CreateNew().Build();

                var user = Builder<User>.CreateNew()
                    .With(x => x.Email = Email)
                    .With(x => x.Password = Password.HashPassword())
                    .With(x => x.Role = role).Build();

                await uow.UserRepository.CreateUserAsync(user).ConfigureAwait(false);

                await uow.SaveAsync().ConfigureAwait(false);

                var userService = new UserService(context, new UnitOfWorkFactory(), config);

                var token = await userService.AuthenticateAsync(Email, Password).ConfigureAwait(false);

                Assert.IsNotNull(token);
            }
        }

        [TestMethod]
        public async Task User_Is_Not_Valid_Should_Null_Async()
        {
            using (var factory = new ContextFactory())
            {
                using (var context = factory.CreateContext())
                {
                    var userService = new UserService(context, new UnitOfWorkFactory(), config);

                    var token = await userService.AuthenticateAsync(Email, Password).ConfigureAwait(false);

                    Assert.IsNull(token, "User doesn’t exist.");
                }

                const int userId = 1;
                using (var context = factory.CreateContext())
                using (var unitOfWork = new UnitOfWorkFactory().CreateUnitOfWork(context))
                {
                    var user = Builder<User>.CreateNew()
                                .With(x => x.Id = userId)
                                .With(x => x.Email = Email)
                                .With(x => x.Password = Password.HashPassword())
                                .Build();

                    await unitOfWork.UserRepository.CreateUserAsync(user).ConfigureAwait(false);

                    await unitOfWork.SaveAsync().ConfigureAwait(false);

                    var userService = new UserService(context, new UnitOfWorkFactory(), config);

                    var token = await userService.AuthenticateAsync(Email, Password).ConfigureAwait(false);

                    Assert.IsNull(token, "User doesn’t have role.");
                }

                using (var context = factory.CreateContext())
                using (var unitOfWork = new UnitOfWorkFactory().CreateUnitOfWork(context))
                {
                    await unitOfWork.UserRepository.DeleteUserAsync(userId).ConfigureAwait(false);

                    await unitOfWork.SaveAsync().ConfigureAwait(false);

                    var userService = new UserService(context, new UnitOfWorkFactory(), config);

                    var token = await userService.AuthenticateAsync(Email, Password).ConfigureAwait(false);

                    Assert.IsNull(token, "User was deleted.");
                }

                using (var context = factory.CreateContext())
                using (var uow = new UnitOfWorkFactory().CreateUnitOfWork(context))
                {
                    var role = Builder<Role>.CreateNew().Build();

                    var user = Builder<User>.CreateNew()
                        .With(x => x.Id = 2)
                        .With(x => x.Email = Email)
                        .With(x => x.Password = Password.HashPassword())
                        .With(x => x.Role = role).Build();

                    await uow.UserRepository.CreateUserAsync(user).ConfigureAwait(false);

                    await uow.SaveAsync().ConfigureAwait(false);

                    var patient = Builder<Patient>.CreateNew()
                        .With(x => x.IsActive = true)
                        .With(x => x.User = user).Build();

                    await uow.PatientRepository.CreatePatientAsync(patient).ConfigureAwait(false);

                    await uow.SaveAsync().ConfigureAwait(false);

                    await uow.PatientRepository.ChangeActiveFlagAsync(patient.Id).ConfigureAwait(false);

                    await uow.SaveAsync().ConfigureAwait(false);

                    var userService = new UserService(context, new UnitOfWorkFactory(), config);

                    var token = await userService.AuthenticateAsync(Email, Password).ConfigureAwait(false);

                    Assert.IsNull(token, "User is an inactive patient.");
                }
            }
        }
    }
}
