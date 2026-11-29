using Dome1.DTOs;

namespace Dome1.Services
{
    public interface IDoctorAvailabilityService
    {
        List<DoctorAvailabilityDto>? GetByDoctorId(int doctorId);

        DoctorAvailabilityDto? GetById(
            int doctorId,
            int availabilityId);

        Task<DoctorAvailabilityDto?> CreateAsync(
            int doctorId,
            CreateDoctorAvailabilityDto dto);
    }
}