using System;
using System.Text.Json.Serialization;
using Dome1.Models;

namespace Dome1.DTOs
{
    public class AppointmentDto
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public DateTime AppointmentDateTime { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public AppointmentType VisitType { get; set; }

        public string ReasonForVisit { get; set; } = string.Empty;
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public AppointmentStatus Status { get; set; }
    }
}