using System.Linq.Expressions;
using Clinic.Core;
using Clinic.Core.Constants;
using Clinic.DB.Entitities;
using Microsoft.EntityFrameworkCore;

namespace Clinic.DB.Helpers
{
    public static class ModelBuilderExtensions
    {
        public static void AddIsDeletedFlag(this ModelBuilder modelBuilder)
        {
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (entityType.ClrType != typeof(Audit))
                {
                    entityType.AddProperty(ShadowProperty.IsDeleted, typeof(bool));

                    var parameter = Expression.Parameter(entityType.ClrType);

                    var propertyMethodInfo = typeof(EF).GetMethod("Property").MakeGenericMethod(typeof(bool));

                    var isDeletedProperty = Expression.Call(propertyMethodInfo, parameter, Expression.Constant(ShadowProperty.IsDeleted));

                    var compareExpression = Expression.MakeBinary(ExpressionType.Equal, isDeletedProperty, Expression.Constant(false));

                    var lambda = Expression.Lambda(compareExpression, parameter);

                    modelBuilder.Entity(entityType.ClrType).HasQueryFilter(lambda);
                }
            }
        }

        public static void Seed(this ModelBuilder modelBuilder)
        {
            var hashedPassword = Extensions.HashPassword("Clinic-1234");

            modelBuilder.Entity<Role>().HasData(
                new
                {
                    Id = 1L,
                    Name = UserRole.SuperAdmin,
                    CanViewPatient = true,
                    CanEditPatient = true,
                    CanDeletePatient = true,

                    CanViewTherapist = true,
                    CanEditTherapist = true,
                    CanDeleteTherapist = true,

                    CanEditClinicOpeningHours = true,
                    CanEditClinicPicture = true,
                    CanEditClinicText = true,

                    CanEditAppointment = true,
                    CanViewAnotherTherapistsAppointment = true,
                    CanDeleteAppointment = true,
                    IsDeleted = false
                },
                new
                {
                    Id = 2L,
                    Name = UserRole.Admin,
                    CanViewPatient = true,
                    CanEditPatient = true,
                    CanDeletePatient = true,

                    CanViewTherapist = true,
                    CanEditTherapist = true,
                    CanDeleteTherapist = true,

                    CanEditClinicOpeningHours = true,
                    CanEditClinicPicture = true,
                    CanEditClinicText = true,

                    CanEditAppointment = true,
                    CanViewAnotherTherapistsAppointment = true,
                    CanDeleteAppointment = true,
                    IsDeleted = false
                },
                new
                {
                    Id = 3L,
                    Name = UserRole.Therapist,
                    CanViewPatient = true,
                    CanEditPatient = true,
                    CanDeletePatient = false,

                    CanViewTherapist = true,
                    CanEditTherapist = false,
                    CanDeleteTherapist = false,

                    CanEditClinicOpeningHours = false,
                    CanEditClinicPicture = false,
                    CanEditClinicText = false,

                    CanEditAppointment = true,
                    CanViewAnotherTherapistsAppointment = false,
                    CanDeleteAppointment = true,
                    IsDeleted = false
                },
                new
                {
                    Id = 4L,
                    Name = UserRole.Assistant,
                    CanViewPatient = true,
                    CanEditPatient = true,
                    CanDeletePatient = false,

                    CanViewTherapist = true,
                    CanEditTherapist = false,
                    CanDeleteTherapist = false,

                    CanEditClinicOpeningHours = false,
                    CanEditClinicPicture = false,
                    CanEditClinicText = false,

                    CanEditAppointment = true,
                    CanViewAnotherTherapistsAppointment = false,
                    CanDeleteAppointment = true,
                    IsDeleted = false
                },
                new
                {
                    Id = 5L,
                    Name = UserRole.Patient,
                    CanViewPatient = true,
                    CanEditPatient = false,
                    CanDeletePatient = false,

                    CanViewTherapist = false,
                    CanEditTherapist = false,
                    CanDeleteTherapist = false,

                    CanEditClinicOpeningHours = false,
                    CanEditClinicPicture = false,
                    CanEditClinicText = false,

                    CanEditAppointment = false,
                    CanViewAnotherTherapistsAppointment = false,
                    CanDeleteAppointment = false,
                    IsDeleted = false
                });

            modelBuilder.Entity<User>().HasData(
                new
                {
                    Id = 1L,
                    Email = "orcsik.janos+sa@i-soft.hu",
                    UserName = UserRole.SuperAdmin,
                    Password = hashedPassword,
                    PhoneNumber = "+36301231234",
                    RoleId = 1L,
                    IsDeleted = false
                },
                new
                {
                    Id = 2L,
                    Email = "orcsik.janos+ad@i-soft.hu",
                    UserName = UserRole.Admin,
                    Password = hashedPassword,
                    PhoneNumber = "+36301231234",
                    RoleId = 2L,
                    IsDeleted = false
                },
                new
                {
                    Id = 3L,
                    Email = "orcsik.janos+th@i-soft.hu",
                    UserName = UserRole.Therapist,
                    Password = hashedPassword,
                    PhoneNumber = "+36301231234",
                    RoleId = 3L,
                    IsDeleted = false
                },
                new
                {
                    Id = 4L,
                    Email = "orcsik.janos+as@i-soft.hu",
                    UserName = UserRole.Assistant,
                    Password = hashedPassword,
                    PhoneNumber = "+36301231234",
                    RoleId = 4L,
                    IsDeleted = false
                },
                new
                {
                    Id = 5L,
                    Email = "orcsik.janos+p@i-soft.hu",
                    UserName = UserRole.Patient,
                    Password = hashedPassword,
                    PhoneNumber = "+36301231234",
                    RoleId = 5L,
                    IsDeleted = false
                });
        }
    }
}