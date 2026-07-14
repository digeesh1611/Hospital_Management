using Microsoft.AspNetCore.Mvc;
using CogMediHospitalManagementSystem.Services;
using CogMediHospitalManagementSystem.Models;

namespace CogMediHospitalManagementSystem.Controllers
{
    [ApiController]
    [Route("api/lab")]
    public class LabController : ControllerBase
    {
        private readonly HospitalService _svc;
        public LabController(HospitalService svc) => _svc = svc;

        [HttpGet("orders")]
        public IActionResult GetOrders() => Ok(_svc.GetLabOrders());

        [HttpGet("patient/{patientId}")]
        public IActionResult GetForPatient(string patientId) => Ok(_svc.GetLabOrdersForPatient(patientId));

        [HttpPost("order")]
        public IActionResult CreateOrder([FromBody] LabOrder order)
        {
            if (order == null || string.IsNullOrWhiteSpace(order.PatientId)) return BadRequest();
            var created = _svc.CreateLabOrder(order);
            return Ok(created);
        }

        [HttpPost("update-status")]
        public IActionResult UpdateStatus([FromBody] LabStatusUpdate req)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.OrderId)) return BadRequest();
            _svc.UpdateLabOrderStatus(req.OrderId, req.Status ?? "COMPLETED", req.Result ?? string.Empty, req.TechnicianName ?? string.Empty);
            return Ok();
        }
    }

    public record LabStatusUpdate(string OrderId, string? Status, string? Result, string? TechnicianName);
}
