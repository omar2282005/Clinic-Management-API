

using Dome1.DTOs;
using Dome1.Models;
using Dome1.Repositories;
using Dome1.UnitOfWork;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Dome1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientsController : ControllerBase
    {
       
        private IUnitOfWork _unitOfWork;

        public PatientsController(
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }



        [HttpGet]
        [Produces("application/json")]

        public IActionResult GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 2,
            [FromQuery] string? name = null)
        {
            if (pageNumber <= 0 || pageSize <= 0)
                return BadRequest(
                    "pageNumber and pageSize must be greater than zero."
                );

            IEnumerable<Patient> query = _unitOfWork.Patients.GetAll();
            if (!string.IsNullOrWhiteSpace(name))
            {
                query=query.Where(p=>p.Name.Contains(name,StringComparison.OrdinalIgnoreCase));
            }

            var patientDtos = query
                .OrderBy(p => p.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new PatientDto
                {
                    Id = p.Id,
                    FullName = p.Name,
                    Age = p.Age
                })
                .ToList();

            return Ok(patientDtos);
        }

        /// <summary>
        /// Gets a patient by ID.
        /// </summary>
        /// <param name="id">The patient ID.</param>
        /// <returns>
        /// The requested patient when found; otherwise, 404 Not Found.
        /// </returns>
        /// <response code="200">Returns the requested patient.</response>
        /// <response code="404">The patient was not found.</response>
        /// 
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(PatientDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetById([FromRoute] int id)
        {
            var patient = _unitOfWork.Patients.GetById(id);
            if (patient == null)
                return NotFound();
             var patientDto = new PatientDto
             {
                        Id = patient.Id,
                        FullName = patient.Name,
                        Age = patient.Age
            };
            return Ok(patientDto);
        }
        /// <summary>
        /// Creates a new patient.
        /// </summary>
        /// <param name="createPatientDto">
        /// The information required to create the patient.
        /// </param>
        /// <returns>The newly created patient.</returns>
        /// <response code="201">The patient was created successfully.</response>
        /// <response code="400">The submitted data is invalid.</response>
        /// <response code="415">The request content type is not supported.</response>
        [HttpPost]
        [Consumes("application/json")]
        [Produces("application/json")]
        [ProducesResponseType(
            typeof(PatientDto),
            StatusCodes.Status201Created
        )]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(
            StatusCodes.Status415UnsupportedMediaType
        )]
        public IActionResult Add([FromBody] CreatePatientDto createPatientDto)
        {
            var patient = new Patient
            {
                Name = createPatientDto.Name,
                Age = createPatientDto.Age
            };

            _unitOfWork.Patients.Add(patient);

            _unitOfWork.Save();

            var patientDto = new PatientDto
            {
                Id = patient.Id,
                FullName = patient.Name,
                Age = patient.Age
            };

            return CreatedAtAction(
                nameof(GetById),
                new { id = patient.Id },
                patientDto
            );
        }
        [HttpPut("{id:int}")]
        public IActionResult Update([FromRoute]int id,[FromBody] Patient updatedPatient)
        {
            

            var patient = _unitOfWork.Patients.GetById(id);


            if (patient == null)
                return NotFound();
            var patientToUpdate = new Patient
            {
                Id = id,
                Name = updatedPatient.Name,
                Age = updatedPatient.Age
            };
            _unitOfWork.Save();
            _unitOfWork.Patients.Update(patientToUpdate);
            return NoContent();
        }
        [HttpDelete("{id:int}")]
        public IActionResult Delete([FromRoute] int id)
        {
            var patient =
                _unitOfWork.Patients.GetById(id);

            if (patient is null)
                return NotFound();

            _unitOfWork.Patients.Delete(patient);

            _unitOfWork.Save();

            return NoContent();
        }


    }

}
