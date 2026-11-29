using Dome1.Common;

namespace Dome1.Models
{
    public class Doctor : IEntity
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Specialty { get; set; } = string.Empty;

        public int DepartmentId { get; set; }

        public Department Department { get; set; } = null!;
        public ICollection<DoctorAvailability> Availabilities { get; set; }
    = new List<DoctorAvailability>();
    }
}