using System.Collections.Generic;
using System.Linq;
using Dome1.Data;
using Dome1.Models;

namespace Dome1.Repositories
{
    public class PatientMedicalHistoryRepository
        : GenericRepository<PatientMedicalHistory>,
          IPatientMedicalHistoryRepository
    {
        public PatientMedicalHistoryRepository(ClinicDbContext context)
            : base(context)
        {
        }

        public List<PatientMedicalHistory> GetByPatientId(int patientId)
        {
            return _context.PatientMedicalHistories
                .Where(history => history.PatientId == patientId)
                .ToList();
        }
    }
}