using Dome1.Models;
using System.Text.Json.Serialization;

public class PatientMedicalHistoryDto
{
    public int Id { get; set; }
    public int PatientId { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public MedicalHistoryType Type { get; set; }

    public string Description { get; set; } = string.Empty;
}