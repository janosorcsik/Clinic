using Clinic.DB;

namespace Clinic.DAL.UnitOfWork
{
    public class UnitOfWorkFactory : IUnitOfWorkFactory
    {
        public IUnitOfWork CreateUnitOfWork(ClinicContext context)
        {
            return new UnitOfWork(context);
        }
    }
}
