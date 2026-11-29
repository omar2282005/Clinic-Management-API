using System;
using Dome1.DTOs;
using Dome1.Services;
using Microsoft.AspNetCore.Mvc;

namespace Dome1.Controllers
{
    [ApiController]
    [Route("api/doctors/{doctorId:int}/availabilities")]
    public class DoctorAvailabilitiesController : ControllerBase
    {
        private readonly IDoctorAvailabilityService _service;

        public DoctorAvailabilitiesController(
            IDoctorAvailabilityService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetByDoctor([FromRoute] int doctorId)
        {
            var availabilities = _service.GetByDoctorId(doctorId);

            if (availabilities is null)
                return NotFound("Doctor not found.");

            return Ok(availabilities);
        }

        [HttpGet("{availabilityId:int}")]
        public IActionResult GetById(
            [FromRoute] int doctorId,
            [FromRoute] int availabilityId)
        {
            var availability = _service.GetById(doctorId, availabilityId);

            if (availability is null)
                return NotFound();

            return Ok(availability);
        }

        [HttpPost]
        public async Task<IActionResult> Add(
            [FromRoute] int doctorId,
            [FromBody] CreateDoctorAvailabilityDto dto)
        {
            try
            {
                var availability =
                    await _service.CreateAsync(doctorId, dto);

                if (availability is null)
                    return NotFound("Doctor not found.");

                return CreatedAtAction(
                    nameof(GetById),
                    new { doctorId, availabilityId = availability.Id },
                    availability);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }
    }
}