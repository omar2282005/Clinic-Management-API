namespace Dome1.Services
{
    public interface IPatientMedicalHistoryService
    {
        List<PatientMedicalHistoryDto>? GetByPatientId(int patientId);

        Task<PatientMedicalHistoryDto?> AddAsync(
            int patientId,
            CreatePatientMedicalHistoryDto dto);
    }
}