using Dome1.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Dome1.Services
{
    public interface IDepartmentService
    {
        IEnumerable<DepartmentDto> GetAll();

        DepartmentDto? GetById(int id);

        Task<DepartmentDto> CreateAsync(CreateDepartmentDto dto);
    }
}