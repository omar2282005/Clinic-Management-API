using Dome1.Services;
using Microsoft.AspNetCore.Mvc;

namespace Dome1.Controllers
{
    [ApiController]
    [Route("api/patients/{patientId:int}/medical-history")]
    public class PatientMedicalHistoryController : ControllerBase
    {
        private readonly IPatientMedicalHistoryService _service;

        public PatientMedicalHistoryController(
            IPatientMedicalHistoryService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetByPatientId([FromRoute] int patientId)
        {
            var history = _service.GetByPatientId(patientId);

            if (history == null)
                return NotFound();

            return Ok(history);
        }

        [HttpPost]
        public async Task<IActionResult> Add(
            [FromRoute] int patientId,
            [FromBody] CreatePatientMedicalHistoryDto dto)
        {
            var createdHistory = await _service.AddAsync(patientId, dto);

            if (createdHistory == null)
                return NotFound();

            return CreatedAtAction(
                nameof(GetByPatientId),
                new { patientId },
                createdHistory);
        }
    }
}
