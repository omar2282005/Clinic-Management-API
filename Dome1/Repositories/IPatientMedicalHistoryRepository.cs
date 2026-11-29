using System.Collections.Generic;
using Dome1.Models;

namespace Dome1.Repositories
{
    public interface IPatientMedicalHistoryRepository
        : IGenericRepository<PatientMedicalHistory>
    {
        List<PatientMedicalHistory> GetByPatientId(int patientId);
    }
}