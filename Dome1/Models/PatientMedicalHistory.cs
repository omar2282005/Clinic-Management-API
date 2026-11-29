using Dome1.Common;

namespace Dome1.Models
{
    public class PatientMedicalHistory : IEntity
    {
        public int Id { get; set; }

        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public MedicalHistoryType Type { get; set; }

        public string Description { get; set; } = string.Empty;
    }
}