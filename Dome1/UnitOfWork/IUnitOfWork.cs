using Dome1.Repositories;

namespace Dome1.UnitOfWork
{
    public interface IUnitOfWork
    {
        IPatientRepository Patients { get; }
        IDoctorRepository Doctors { get; }
        IDepartmentRepository Departments { get; }
        IDoctorAvailabilityRepository DoctorAvailabilities { get; }
        IAppointmentRepository Appointments { get; }
        IPatientMedicalHistoryRepository PatientMedicalHistories { get; }
        Task<int> SaveAsync();
    }
}