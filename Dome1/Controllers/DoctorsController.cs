using Dome1.DTOs;
using Dome1.Services;
using Microsoft.AspNetCore.Mvc;

namespace Dome1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorsController : ControllerBase
    {
        private readonly IDoctorService _doctorService;

        public DoctorsController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_doctorService.GetAll());
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById([FromRoute] int id)
        {
            var doctor = _doctorService.GetById(id);

            if (doctor is null)
                return NotFound();

            return Ok(doctor);
        }

        [HttpPost]
        public async Task<IActionResult> Add(
            [FromBody] CreateDoctorDto dto)
        {
            var doctor = await _doctorService.CreateAsync(dto);

            if (doctor is null)
                return BadRequest("DepartmentId does not refer to an existing department.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = doctor.Id },
                doctor);
        }
    }
}