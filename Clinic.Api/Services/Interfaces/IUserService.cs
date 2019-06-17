using System.Threading.Tasks;

namespace Clinic.Api.Services
{
    public interface IUserService
    {
        Task<string> AuthenticateAsync(string email, string password);
    }
}
