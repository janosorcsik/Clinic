using System.Linq;
using System.Threading.Tasks;
using Clinic.DAL.Dtos;
using Clinic.DB;
using Clinic.DB.Entitities;
using Microsoft.EntityFrameworkCore;

namespace Clinic.DAL.Repositories
{
    public class UserRepository : RepositoryBase<User>, IUserRepository
    {
        public UserRepository(ClinicContext context)
            : base(context)
        {
        }

        public async Task CreateUserAsync(User user) => await CreateAsync(user).ConfigureAwait(false);

        public async Task DeleteUserAsync(long id) => await DeleteAsync(id).ConfigureAwait(false);

        public async Task<UserWithRoleDto> GetUserWithRoleAsync(string email) =>
            await (from u in Context.Users
                   join r in Context.Roles on u.Role.Id equals r.Id
                   join p in Context.Patients.Where(x => !x.IsActive) on u.Id equals p.User.Id into pp
                   from p in pp.DefaultIfEmpty()
                   where u.Email == email && p == null
                   select new UserWithRoleDto
                   {
                       UserId = u.Id,
                       Password = u.Password,
                       Role = new RoleDto
                       {
                           Name = r.Name,

                           CanViewPatient = r.CanViewPatient,
                           CanEditPatient = r.CanEditPatient,
                           CanDeletePatient = r.CanDeletePatient,

                           CanViewTherapist = r.CanViewTherapist,
                           CanEditTherapist = r.CanEditTherapist,
                           CanDeleteTherapist = r.CanDeleteTherapist,

                           CanEditClinicOpeningHours = r.CanEditClinicOpeningHours,
                           CanEditClinicPicture = r.CanEditClinicPicture,
                           CanEditClinicText = r.CanEditClinicText,

                           CanEditAppointment = r.CanEditAppointment,
                           CanViewAnotherTherapistsAppointment = r.CanViewAnotherTherapistsAppointment,
                           CanDeleteAppointment = r.CanDeleteAppointment
                       }
                   })
                    .AsNoTracking()
                    .FirstOrDefaultAsync()
                    .ConfigureAwait(false);
    }
}
