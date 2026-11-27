using Dome1.Repositories;

namespace Dome1.UnitOfWork
{
    public interface IUnitOfWork
    {
        IPatientRepository Patients { get; }

        int Save();
    }
}