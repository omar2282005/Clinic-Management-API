using Dome1.DTOs;
using Dome1.Models;
using Dome1.UnitOfWork;

namespace Dome1.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DepartmentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<DepartmentDto> GetAll()
        {
            return _unitOfWork.Departments.GetAll()
                .Select(department => new DepartmentDto
                {
                    Id = department.Id,
                    Name = department.Name
                })
                .ToList();
        }

        public DepartmentDto? GetById(int id)
        {
            var department = _unitOfWork.Departments.GetById(id);

            if (department is null)
                return null;

            return new DepartmentDto
            {
                Id = department.Id,
                Name = department.Name
            };
        }

        public async Task<DepartmentDto> CreateAsync(CreateDepartmentDto dto)
        {
            var department = new Department
            {
                Name = dto.Name
            };

            _unitOfWork.Departments.Add(department);
            await _unitOfWork.SaveAsync();

            return new DepartmentDto
            {
                Id = department.Id,
                Name = department.Name
            };
        }
    }
}