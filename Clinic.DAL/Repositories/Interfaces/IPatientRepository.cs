using System.Threading.Tasks;
using Clinic.DB.Entitities;

namespace Clinic.DAL.Repositories
{
    public interface IPatientRepository
    {
        Task CreatePatientAsync(Patient patient);
        Task ChangeActiveFlagAsync(long id);
    }
}