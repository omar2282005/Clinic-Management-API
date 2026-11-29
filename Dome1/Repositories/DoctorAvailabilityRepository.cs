using System.Collections.Generic;
using System.Linq;
using Dome1.Data;
using Dome1.Models;

namespace Dome1.Repositories
{
    public class DoctorAvailabilityRepository
        : GenericRepository<DoctorAvailability>,
          IDoctorAvailabilityRepository
    {
        public DoctorAvailabilityRepository(ClinicDbContext context)
            : base(context)
        {
        }

        public List<DoctorAvailability> GetByDoctorId(int doctorId)
        {
            return _context.DoctorAvailabilities
                .Where(a => a.DoctorId == doctorId)
                .OrderBy(a => a.Day)
                .ThenBy(a => a.StartTime)
                .ToList();
        }
    }
}