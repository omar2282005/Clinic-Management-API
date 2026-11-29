
using Dome1.Common;

namespace Dome1.Models
{
    public class Patient:IEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public bool IsDeleted { get; set; }
    }
}
