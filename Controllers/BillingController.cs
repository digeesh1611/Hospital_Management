using Microsoft.AspNetCore.Mvc;
using CogMediHospitalManagementSystem.Services;
using CogMediHospitalManagementSystem.Models;

namespace CogMediHospitalManagementSystem.Controllers
{
    [ApiController]
    [Route("api/billing")]
    public class BillingController : ControllerBase
    {
        private readonly HospitalService _svc;
        public BillingController(HospitalService svc) => _svc = svc;

        [HttpGet]
        public IActionResult GetAll() => Ok(_svc.GetBillingRecords());

        [HttpGet("patient/{patientId}")]
        public IActionResult GetForPatient(string patientId)
        {
            var bill = _svc.GetBillingForPatient(patientId);
            return bill == null ? NotFound() : Ok(bill);
        }

        [HttpPost("generate")]
        public IActionResult Generate([FromBody] GenerateBillRequest req)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.PatientId)) return BadRequest();
            var bill = _svc.GenerateBill(req.PatientId, req.Consultation, req.Lab, req.Medicine, req.Room);
            return Ok(bill);
        }

        [HttpPost("pay/{billingId}")]
        public IActionResult Pay(string billingId)
        {
            if (string.IsNullOrWhiteSpace(billingId)) return BadRequest();
            _svc.ProcessPayment(billingId);
            return Ok();
        }

        [HttpPost("discharge/{patientId}")]
        public IActionResult Discharge(string patientId, [FromBody] DischargeRequest req)
        {
            if (string.IsNullOrWhiteSpace(patientId)) return BadRequest();
            _svc.DischargePatient(patientId, req?.Remarks ?? string.Empty);
            return Ok();
        }
    }

    public record GenerateBillRequest(string PatientId, decimal Consultation, decimal Lab, decimal Medicine, decimal Room);
    public record DischargeRequest(string Remarks);
}
