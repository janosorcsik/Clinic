namespace Clinic.Api.Services
{
    public interface IUserService
    {
        string Authenticate(string email, string password);
    }
}
