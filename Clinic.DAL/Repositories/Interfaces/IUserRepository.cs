using Clinic.DAL.Dtos;

namespace Clinic.DAL.Repositories
{
    public interface IUserRepository
    {
        UserWithRoleDto GetUserWithRole(string email, string hashedPassword);
    }
}
