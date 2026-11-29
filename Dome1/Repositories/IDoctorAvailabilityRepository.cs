using System.Collections.Generic;
using Dome1.Models;

namespace Dome1.Repositories
{
    public interface IDoctorAvailabilityRepository
        : IGenericRepository<DoctorAvailability>
    {
        List<DoctorAvailability> GetByDoctorId(int doctorId);
    }
}