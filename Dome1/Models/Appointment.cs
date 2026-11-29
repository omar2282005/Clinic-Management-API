using System;
using Dome1.Common;

namespace Dome1.Models
{
    public class Appointment : IEntity
    {
        public int Id { get; set; }
        public string ReasonForVisit { get; set; } = string.Empty;

        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; } = null!;

        public DateTime AppointmentDateTime { get; set; }

        public AppointmentType VisitType { get; set; }
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;
    }
}