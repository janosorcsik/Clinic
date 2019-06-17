using System.Threading.Tasks;
using Clinic.DAL.Dtos;
using Clinic.DB.Entitities;

namespace Clinic.DAL.Repositories
{
    public interface IUserRepository
    {
        Task CreateUserAsync(User user);
        Task DeleteUserAsync(long id);
        Task<UserWithRoleDto> GetUserWithRoleAsync(string email, string hashedPassword);
    }
}
