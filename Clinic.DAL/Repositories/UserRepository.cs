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

        public Task<UserWithRoleDto> GetUserWithRoleAsync(string email) => Context.Users.AsNoTracking().Where(x => x.Email == email).Select(x => new UserWithRoleDto
        {
            UserId = x.Id,
            Password = x.Password,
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
        }).FirstOrDefaultAsync();
    }
}
