using Dome1.Data;
using Dome1.Repositories;

namespace Dome1.UnitOfWork
{
    public class ClinicUnitOfWork : IUnitOfWork
    {
        private readonly ClinicDbContext _context;
        private IPatientRepository? _patients;

        public ClinicUnitOfWork(ClinicDbContext context)
        {
            _context = context;
        }

        public IPatientRepository Patients
        {
            get
            {
                return _patients ??=
                    new PatientRepository(_context);
            }
        }

        public int Save()
        {
            return _context.SaveChanges();
        }
    }
}