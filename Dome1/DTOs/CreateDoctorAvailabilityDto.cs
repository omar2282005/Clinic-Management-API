using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Dome1.DTOs
{
    public class CreateDoctorAvailabilityDto
    {
        [Required]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public DayOfWeek? Day { get; set; }

        public TimeOnly StartTime { get; set; }

        public TimeOnly EndTime { get; set; }
    }
}