using System.Threading.Tasks;
using Dome1.DTOs;

namespace Dome1.Services
{
    public interface IAppointmentService
    {
        Task<AppointmentDto?> CreateAsync(CreateAppointmentDto dto);
        AppointmentDto? GetById(int id);
        Task<List<AppointmentDto>?> GetByPatientIdAsync(int patientId);
        Task<List<AppointmentDto>?> GetByDoctorIdAsync(int doctorId);
        Task<AppointmentDto?> CancelAsync(int appointmentId);
    }
}