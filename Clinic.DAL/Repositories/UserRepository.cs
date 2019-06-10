using System.Linq;
using Clinic.DAL.Dtos;
using Clinic.DB;
using Clinic.DB.Entitities;

namespace Clinic.DAL.Repositories
{
    public class UserRepository : RepositoryBase<User>, IUserRepository
    {
        public UserRepository(ClinicContext context)
            : base(context)
        {
        }

        public UserWithRoleDto GetUserWithRole(string email, string hashedPassword) =>
            Context.Users.Where(x => x.Email == email && x.Password == hashedPassword).Select(x => new UserWithRoleDto
            {
                UserId = x.Id,
                Role = new RoleDto
                {
                    Name = x.Role.Name,

                    CanViewPatient = x.Role.CanViewPatient,
                    CanEditPatient = x.Role.CanEditPatient,
                    CanDeletePatient = x.Role.CanDeletePatient,

                    CanViewTherapist = x.Role.CanViewTherapist,
                    CanEditTherapist = x.Role.CanEditTherapist,
                    CanDeleteTherapist = x.Role.CanDeleteTherapist,

                    CanEditClinicOpeningHours = x.Role.CanEditClinicOpeningHours,
                    CanEditClinicPicture = x.Role.CanEditClinicPicture,
                    CanEditClinicText = x.Role.CanEditClinicText,

                    CanEditAppointment = x.Role.CanEditAppointment,
                    CanViewAnotherTherapistsAppointment = x.Role.CanViewAnotherTherapistsAppointment,
                    CanDeleteAppointment = x.Role.CanDeleteAppointment
                }
            }).FirstOrDefault();
    }
}
