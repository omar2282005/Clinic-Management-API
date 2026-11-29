using Dome1.DTOs;
using Dome1.Models;
using Dome1.UnitOfWork;

namespace Dome1.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DoctorService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<DoctorDto> GetAll()
        {
            return _unitOfWork.Doctors.GetAll()
                .Select(MapToDto)
                .ToList();
        }

        public DoctorDto? GetById(int id)
        {
            var doctor = _unitOfWork.Doctors.GetById(id);

            return doctor is null ? null : MapToDto(doctor);
        }

        public async Task<DoctorDto?> CreateAsync(CreateDoctorDto dto)
        {
            var department = _unitOfWork.Departments
                .GetById(dto.DepartmentId);

            if (department is null)
                return null;

            var doctor = new Doctor
            {
                Name = dto.Name,
                Specialty = dto.Specialty,
                DepartmentId = dto.DepartmentId
            };

            _unitOfWork.Doctors.Add(doctor);
            await _unitOfWork.SaveAsync();

            return MapToDto(doctor);
        }

        private static DoctorDto MapToDto(Doctor doctor)
        {
            return new DoctorDto
            {
                Id = doctor.Id,
                Name = doctor.Name,
                Specialty = doctor.Specialty,
                DepartmentId = doctor.DepartmentId
            };
        }
    }
}