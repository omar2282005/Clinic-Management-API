using System;
using System.Threading.Tasks;
using Dome1.Models;

namespace Dome1.Repositories
{
    public interface IAppointmentRepository
        : IGenericRepository<Appointment>
    {
        Task<bool> IsBookedAtAsync(
            int doctorId,
            DateTime appointmentDateTime);
        Task<List<Appointment>> GetByPatientIdAsync(int patientId);
        Task<List<Appointment>> GetByDoctorIdAsync(int doctorId);
    }
}