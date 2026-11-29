using Dome1.Data;
using Dome1.Repositories;

namespace Dome1.UnitOfWork
{
    public class ClinicUnitOfWork : IUnitOfWork
    {
        private readonly ClinicDbContext _context;
        private IPatientRepository? _patients;
        private IDoctorRepository? _doctors;
        private IDepartmentRepository _department;
        private IDoctorAvailabilityRepository? _doctorAvailabilities;
        private IAppointmentRepository _appointment;
        private IPatientMedicalHistoryRepository? _patientMedicalHistories;
        public ClinicUnitOfWork(ClinicDbContext context)
        {
            _context = context;
        }

        public IPatientMedicalHistoryRepository PatientMedicalHistories
        {
            get
            {
                return _patientMedicalHistories ??=
                    new PatientMedicalHistoryRepository(_context);
            }
        }

        public IDoctorAvailabilityRepository DoctorAvailabilities
        {
            get
            {
                return _doctorAvailabilities ??=
                    new DoctorAvailabilityRepository(_context);
            }
        }
        
       

        public IPatientRepository Patients
        {
            get
            {
                return _patients ??=
                    new PatientRepository(_context);
            }
        }
        public IDoctorRepository Doctors
        {
            get
            {
                return _doctors ??= new DoctorRepository(_context);
            }
        }
        public IDepartmentRepository Departments
        {
            get
            {
                return _department ??= new DepartmentRepository(_context);
            }
        }

        public IAppointmentRepository Appointments
        {
            get
            {
                return _appointment ??= new AppointmentRepository(_context);
            }
        }

        public Task<int> SaveAsync()
        {
            return _context.SaveChangesAsync();
        }
    }
}