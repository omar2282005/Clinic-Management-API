using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Dome1.Models;

namespace Dome1.DTOs
{
    public class CreateAppointmentDto
    {
        [Range(1, int.MaxValue)]
        public int PatientId { get; set; }

        [Range(1, int.MaxValue)]
        public int DoctorId { get; set; }

        [Required]
        public DateTime? AppointmentDateTime { get; set; }

        [Required]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public AppointmentType? VisitType { get; set; }

        [Required]
        [StringLength(500, MinimumLength = 2)]
        public string ReasonForVisit { get; set; } = string.Empty;
    }
}