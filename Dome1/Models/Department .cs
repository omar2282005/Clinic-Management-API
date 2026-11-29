using Dome1.Common;

namespace Dome1.Models
{
    public class Department : IEntity
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
    }
}