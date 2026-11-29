using System;
using System.Threading.Tasks;
using Dome1.Data;
using Dome1.Models;
using Microsoft.EntityFrameworkCore;

namespace Dome1.Repositories
{
    public class AppointmentRepository
        : GenericRepository<Appointment>, IAppointmentRepository
    {
        public AppointmentRepository(ClinicDbContext context)
            : base(context)
        {
        }

        public Task<bool> IsBookedAtAsync(
            int doctorId,
            DateTime appointmentDateTime)
        {
            return _context.Appointments.AnyAsync(a =>
                a.DoctorId == doctorId &&
                a.AppointmentDateTime == appointmentDateTime &&
                a.Status == AppointmentStatus.Scheduled);
        }
        public async Task<List<Appointment>> GetByPatientIdAsync(int patientId)
        {
            return await _context.Appointments
                .AsNoTracking()
                .Where(a => a.PatientId == patientId)
                .OrderBy(a => a.AppointmentDateTime)
                .ToListAsync();
        }

        public async Task<List<Appointment>> GetByDoctorIdAsync(int doctorId)
        {
            return await _context.Appointments
                .AsNoTracking()
                .Where(a => a.DoctorId == doctorId)
                .OrderBy(a => a.AppointmentDateTime)
                .ToListAsync();
        }
    }
}