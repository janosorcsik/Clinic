using Clinic.DB;

namespace Clinic.DAL.UnitOfWork
{
    public interface IUnitOfWorkFactory
    {
        IUnitOfWork CreateUnitOfWork(ClinicContext context);
    }
}
