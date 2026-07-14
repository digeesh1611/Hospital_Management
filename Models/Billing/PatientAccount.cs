using System;
using System.ComponentModel.DataAnnotations;

namespace CogMediHospitalManagementSystem.Models
{
    // Represents a row in Patient Accounts & Discharge Log table
    public class PatientAccount
    {
        [Key]
        public string PatientAccountId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public string PatientId { get; set; } = string.Empty;

        public string PatientName { get; set; } = string.Empty;

        // e.g., ADMITTED, DISCHARGED, ACTIVE
        public string Status { get; set; } = string.Empty;

        // e.g., Pending, PartiallyPaid, Paid
        public string BillStatus { get; set; } = string.Empty;

        // Link to manage (BillingDischargeId)
        public string BillingDischargeId { get; set; } = string.Empty;

        public decimal BalanceAmount { get; set; } = 0m;

        public DateTime LastUpdated { get; set; } = DateTime.Now;
    }
}
