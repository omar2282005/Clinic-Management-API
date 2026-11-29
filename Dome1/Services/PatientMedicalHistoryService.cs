using Dome1.Models;
using Dome1.Services;
using Dome1.UnitOfWork;

public class PatientMedicalHistoryService : IPatientMedicalHistoryService
{
    private readonly IUnitOfWork _unitOfWork;

    public PatientMedicalHistoryService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public List<PatientMedicalHistoryDto>? GetByPatientId(int patientId)
    {
        var patient = _unitOfWork.Patients.GetById(patientId);

        if (patient == null || patient.IsDeleted)
            return null;

        return _unitOfWork.PatientMedicalHistories
            .GetByPatientId(patientId)
            .Select(history => new PatientMedicalHistoryDto
            {
                Id = history.Id,
                PatientId = history.PatientId,
                Type = history.Type,
                Description = history.Description
            })
            .ToList();
    }

    public async Task<PatientMedicalHistoryDto?> AddAsync(
        int patientId,
        CreatePatientMedicalHistoryDto dto)
    {
        var patient = _unitOfWork.Patients.GetById(patientId);

        if (patient == null || patient.IsDeleted)
            return null;

        var history = new PatientMedicalHistory
        {
            PatientId = patientId,
            Type = dto.Type!.Value,
            Description = dto.Description
        };

        _unitOfWork.PatientMedicalHistories.Add(history);
        await _unitOfWork.SaveAsync();

        return new PatientMedicalHistoryDto
        {
            Id = history.Id,
            PatientId = history.PatientId,
            Type = history.Type,
            Description = history.Description
        };
    }
}