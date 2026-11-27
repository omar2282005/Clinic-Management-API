
using Dome1.Data;
using Dome1.Models;

namespace Dome1.Repositories
{
    public class PatientRepository
        : GenericRepository<Patient>,
          IPatientRepository
    {
        public PatientRepository(
            ClinicDbContext context)
            : base(context)
        {
        }
    }
}