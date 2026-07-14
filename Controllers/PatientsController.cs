using Microsoft.AspNetCore.Mvc;
using CogMediHospitalManagementSystem.Services;
using CogMediHospitalManagementSystem.Models;

namespace CogMediHospitalManagementSystem.Controllers
{
    [ApiController]
    [Route("api/patients")]
    public class PatientsController : ControllerBase
    {
        private readonly HospitalService _svc;
        public PatientsController(HospitalService svc) => _svc = svc;

        [HttpGet]
        public IActionResult GetAll() => Ok(_svc.GetPatients());

        [HttpGet("Name")]
        public IActionResult Get(string id)
        {
            var p = _svc.GetPatient(id);
            return p == null ? NotFound() : Ok(p);
        }

        [HttpPost("")]
        public IActionResult Create([FromBody] Patient patient)
        {
            if (patient == null) return BadRequest();
            var created = _svc.RegisterPatient(patient);
            return CreatedAtAction(nameof(Get), new { id = created.PatientId }, created);
        }
    }
}
