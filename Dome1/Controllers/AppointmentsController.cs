using System;
using Dome1.DTOs;
using Dome1.Services;
using Microsoft.AspNetCore.Mvc;

namespace Dome1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _service;

        public AppointmentsController(IAppointmentService service)
        {
            _service = service;
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById([FromRoute] int id)
        {
            var appointment = _service.GetById(id);

            if (appointment is null)
                return NotFound();

            return Ok(appointment);
        }

        [HttpPost]
        public async Task<IActionResult> Add(
            [FromBody] CreateAppointmentDto dto)
        {
            try
            {
                var appointment = await _service.CreateAsync(dto);

                if (appointment is null)
                    return NotFound("Patient or doctor not found.");

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = appointment.Id },
                    appointment);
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
        [HttpGet("by-patient/{patientId:int}")]
        public async Task<IActionResult> GetByPatientId(int patientId)
        {
            var appointments = await _service.GetByPatientIdAsync(patientId);

            if (appointments == null)
                return NotFound();

            return Ok(appointments);
        }

        [HttpGet("by-doctor/{doctorId:int}")]
        public async Task<IActionResult> GetByDoctorId(int doctorId)
        {
            var appointments = await _service.GetByDoctorIdAsync(doctorId);

            if (appointments == null)
                return NotFound();

            return Ok(appointments);
        }
        [HttpPatch("{id:int}/cancel")]
        public async Task<IActionResult> Cancel(int id)
        {
            try
            {
                var appointment = await _service.CancelAsync(id);

                if (appointment == null)
                    return NotFound();

                return Ok(appointment);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }
    }
}