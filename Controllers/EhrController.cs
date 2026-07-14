using Microsoft.AspNetCore.Mvc;
using CogMediHospitalManagementSystem.Services;
using CogMediHospitalManagementSystem.Models;

namespace CogMediHospitalManagementSystem.Controllers
{
    [ApiController]
    [Route("api/ehr")]
    public class EhrController : ControllerBase
    {
        private readonly HospitalService _svc;
        public EhrController(HospitalService svc) => _svc = svc;

        [HttpGet]
        public IActionResult GetAll() => Ok(_svc.GetEhrRecords());

        [HttpGet("patient/{patientId}")]
        public IActionResult GetForPatient(string patientId) => Ok(_svc.GetEhrForPatient(patientId));

        [HttpPost]
        public IActionResult Create([FromBody] EhrRecord record)
        {
            if (record == null || string.IsNullOrWhiteSpace(record.PatientId)) return BadRequest();
            var created = _svc.CreateEhr(record);
            return Ok(created);
        }
    }
}
