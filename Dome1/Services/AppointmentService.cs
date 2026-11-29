using System;
using System.Linq;
using System.Threading.Tasks;
using Dome1.DTOs;
using Dome1.Models;
using Dome1.UnitOfWork;

namespace Dome1.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AppointmentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public AppointmentDto? GetById(int id)
        {
            var appointment = _unitOfWork.Appointments.GetById(id);

            if (appointment is null)
                return null;

            return new AppointmentDto
            {
                Id = appointment.Id,
                PatientId = appointment.PatientId,
                DoctorId = appointment.DoctorId,
                AppointmentDateTime = appointment.AppointmentDateTime,
                VisitType = appointment.VisitType,
                ReasonForVisit = appointment.ReasonForVisit,
                Status = appointment.Status
            };
        }
        public async Task<AppointmentDto?> CreateAsync(
            CreateAppointmentDto dto)
        {
            if (dto.AppointmentDateTime is null || dto.VisitType is null)
                throw new ArgumentException(
                    "Appointment date/time and visit type are required.");

            var patient = _unitOfWork.Patients.GetById(dto.PatientId);
            var doctor = _unitOfWork.Doctors.GetById(dto.DoctorId);

            if (patient is null || patient.IsDeleted || doctor is null)
                return null;

            var appointmentDateTime = dto.AppointmentDateTime.Value;
            var appointmentTime =
                TimeOnly.FromDateTime(appointmentDateTime);

            var isAvailable = _unitOfWork.DoctorAvailabilities
                .GetByDoctorId(doctor.Id)
                .Any(slot =>
                    slot.Day == appointmentDateTime.DayOfWeek &&
                    slot.StartTime <= appointmentTime &&
                    appointmentTime < slot.EndTime);

            if (!isAvailable)
                throw new ArgumentException(
                    "The requested time is outside the doctor's availability.");

            var isAlreadyBooked =
                await _unitOfWork.Appointments.IsBookedAtAsync(
                    doctor.Id,
                    appointmentDateTime);

            if (isAlreadyBooked)
                throw new InvalidOperationException(
                    "The doctor already has an appointment at that start time.");

            var appointment = new Appointment
            {
                PatientId = patient.Id,
                DoctorId = doctor.Id,
                AppointmentDateTime = appointmentDateTime,
                VisitType = dto.VisitType.Value,
                ReasonForVisit = dto.ReasonForVisit.Trim()
            };

            _unitOfWork.Appointments.Add(appointment);
            await _unitOfWork.SaveAsync();

            return new AppointmentDto
            {
                Id = appointment.Id,
                PatientId = appointment.PatientId,
                DoctorId = appointment.DoctorId,
                AppointmentDateTime = appointment.AppointmentDateTime,
                VisitType = appointment.VisitType,
                ReasonForVisit = appointment.ReasonForVisit
            };
        }
        public async Task<List<AppointmentDto>?> GetByPatientIdAsync(int patientId)
        {
            var patient = _unitOfWork.Patients.GetById(patientId);

            if (patient == null || patient.IsDeleted)
                return null;

            var appointments =
                await _unitOfWork.Appointments.GetByPatientIdAsync(patientId);

            return appointments.Select(MapToDto).ToList();
        }

        public async Task<List<AppointmentDto>?> GetByDoctorIdAsync(int doctorId)
        {
            var doctor = _unitOfWork.Doctors.GetById(doctorId);

            if (doctor == null)
                return null;

            var appointments =
                await _unitOfWork.Appointments.GetByDoctorIdAsync(doctorId);

            return appointments.Select(MapToDto).ToList();
        }
        public async Task<AppointmentDto?> CancelAsync(int appointmentId)
        {
            var appointment = _unitOfWork.Appointments.GetById(appointmentId);

            if (appointment == null)
                return null;

            if (appointment.Status != AppointmentStatus.Scheduled)
                throw new InvalidOperationException(
                    "Only scheduled appointments can be cancelled.");

            appointment.Status = AppointmentStatus.Cancelled;

            await _unitOfWork.SaveAsync();

            return MapToDto(appointment);
        }

        private static AppointmentDto MapToDto(Appointment appointment)
        {
            return new AppointmentDto
            {
                Id = appointment.Id,
                PatientId = appointment.PatientId,
                DoctorId = appointment.DoctorId,
                AppointmentDateTime = appointment.AppointmentDateTime,
                VisitType = appointment.VisitType,
                ReasonForVisit = appointment.ReasonForVisit,
                Status = appointment.Status
            };
        }
    }
}