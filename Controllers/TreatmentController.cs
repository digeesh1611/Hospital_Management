using Microsoft.AspNetCore.Mvc;
using CogMediHospitalManagementSystem.Services;
using CogMediHospitalManagementSystem.Models;

namespace CogMediHospitalManagementSystem.Controllers
{
    [ApiController]
    [Route("api/treatments")]
    public class TreatmentController : ControllerBase
    {
        private readonly HospitalService _svc;
        public TreatmentController(HospitalService svc) => _svc = svc;

        [HttpGet]
        public IActionResult GetAll() => Ok(_svc.GetTreatments());

        [HttpGet("patient/{patientId}")]
        public IActionResult GetForPatient(string patientId) => Ok(_svc.GetTreatmentsForPatient(patientId));

        [HttpPost]
        public IActionResult Create([FromBody] TreatmentPlan plan)
        {
            if (plan == null || string.IsNullOrWhiteSpace(plan.PatientId)) return BadRequest();
            var created = _svc.CreateTreatmentPlan(plan);
            return Ok(created);
        }
    }
}
