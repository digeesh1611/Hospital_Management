using Microsoft.AspNetCore.Mvc;
using CogMediHospitalManagementSystem.Services;
using CogMediHospitalManagementSystem.Models;

namespace CogMediHospitalManagementSystem.Controllers
{
    [ApiController]
    [Route("api/pharmacy")]
    public class PharmacyController : ControllerBase
    {
        private readonly HospitalService _svc;
        public PharmacyController(HospitalService svc) => _svc = svc;

        [HttpGet]
        public IActionResult GetAll() => Ok(_svc.GetPharmacyRecords());

        [HttpPost("dispense")]
        public IActionResult Dispense([FromBody] DispenseRequest req)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.PharmacyRecordId)) return BadRequest();
            _svc.DispenseMedicine(req.PharmacyRecordId, req.PharmacistName ?? "");
            return Ok();
        }
    }

    public record DispenseRequest(string PharmacyRecordId, string? PharmacistName);
}
