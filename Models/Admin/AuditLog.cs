using System;
using System.ComponentModel.DataAnnotations;

namespace CogMediHospitalManagementSystem.Models
{
    public class AuditLog
    {
        [Key]
        public string AuditId { get; set; } = Guid.NewGuid().ToString();

        public string Action { get; set; } = string.Empty;
        public string PerformedBy { get; set; } = string.Empty;
        public DateTime PerformedAt { get; set; } = DateTime.Now;
        public string Details { get; set; } = string.Empty;
    }
}