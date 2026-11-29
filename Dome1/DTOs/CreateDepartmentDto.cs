using System.ComponentModel.DataAnnotations;

namespace Dome1.DTOs
{
    public class CreateDepartmentDto
    {
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;
    }
}