using System;
using System.Text.Json.Serialization;

namespace Dome1.DTOs
{
    public class DoctorAvailabilityDto
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public DayOfWeek Day { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
    }
}