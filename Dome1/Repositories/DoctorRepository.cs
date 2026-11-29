using Dome1.Data;
using Dome1.Models;

namespace Dome1.Repositories
{
    public class DoctorRepository
        : GenericRepository<Doctor>, IDoctorRepository
    {
        public DoctorRepository(ClinicDbContext context)
            : base(context)
        {
        }
    }
}