using Dome1.DTOs;

namespace Dome1.Services
{
    public interface IDoctorService
    {
        IEnumerable<DoctorDto> GetAll();

        DoctorDto? GetById(int id);

        Task<DoctorDto?> CreateAsync(CreateDoctorDto dto);
    }
}