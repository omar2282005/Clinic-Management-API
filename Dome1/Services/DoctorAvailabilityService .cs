using System;
using System.Linq;
using Dome1.DTOs;
using Dome1.Models;
using Dome1.UnitOfWork;

namespace Dome1.Services
{
    public class DoctorAvailabilityService : IDoctorAvailabilityService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DoctorAvailabilityService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public List<DoctorAvailabilityDto>? GetByDoctorId(int doctorId)
        {
            if (_unitOfWork.Doctors.GetById(doctorId) is null)
                return null;

            return _unitOfWork.DoctorAvailabilities
                .GetByDoctorId(doctorId)
                .Select(ToDto)
                .ToList();
        }

        public DoctorAvailabilityDto? GetById(
            int doctorId,
            int availabilityId)
        {
            if (_unitOfWork.Doctors.GetById(doctorId) is null)
                return null;

            var availability = _unitOfWork.DoctorAvailabilities
                .GetById(availabilityId);

            if (availability is null || availability.DoctorId != doctorId)
                return null;

            return ToDto(availability);
        }

        public async Task<DoctorAvailabilityDto?> CreateAsync(
            int doctorId,
            CreateDoctorAvailabilityDto dto)
        {
            if (_unitOfWork.Doctors.GetById(doctorId) is null)
                return null;

            if (dto.Day is null || dto.StartTime >= dto.EndTime)
                throw new ArgumentException(
                    "Choose a day and ensure the end time is after the start time.");

            var day = dto.Day.Value;
            var existing = _unitOfWork.DoctorAvailabilities
                .GetByDoctorId(doctorId);

            var overlaps = existing.Any(a =>
                a.Day == day &&
                dto.StartTime < a.EndTime &&
                dto.EndTime > a.StartTime);

            if (overlaps)
                throw new InvalidOperationException(
                    "This time overlaps an existing availability period.");

            var availability = new DoctorAvailability
            {
                DoctorId = doctorId,
                Day = day,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime
            };

            _unitOfWork.DoctorAvailabilities.Add(availability);
            await _unitOfWork.SaveAsync();

            return ToDto(availability);
        }

        private static DoctorAvailabilityDto ToDto(
            DoctorAvailability availability)
        {
            return new DoctorAvailabilityDto
            {
                Id = availability.Id,
                DoctorId = availability.DoctorId,
                Day = availability.Day,
                StartTime = availability.StartTime,
                EndTime = availability.EndTime
            };
        }
    }
}