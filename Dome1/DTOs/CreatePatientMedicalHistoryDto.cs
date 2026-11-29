using Dome1.Models;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

public class CreatePatientMedicalHistoryDto
{
    [Required]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public MedicalHistoryType? Type { get; set; }

    [Required]
    [StringLength(500, MinimumLength = 2)]
    public string Description { get; set; } = string.Empty;
}