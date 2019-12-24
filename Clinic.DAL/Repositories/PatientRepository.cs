using System.Threading.Tasks;
using Clinic.DB;
using Clinic.DB.Entitities;

namespace Clinic.DAL.Repositories
{
    public class PatientRepository : RepositoryBase<Patient>, IPatientRepository
    {
        public PatientRepository(ClinicContext context)
            : base(context)
        {
        }

        public async Task CreatePatientAsync(Patient patient) => await CreateAsync(patient).ConfigureAwait(false);

        public async Task ChangeActiveFlagAsync(long id)
        {
            var entity = await Context.Patients.FindAsync(id).ConfigureAwait(false);
            entity.IsActive = !entity.IsActive;

            Update(entity);
        }
    }
}