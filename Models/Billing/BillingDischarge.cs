using System;
using System.ComponentModel.DataAnnotations;

namespace CogMediHospitalManagementSystem.Models
{
    public enum DischargeStatus
    {
        Active,
        PendingDischarge,
        Discharged
    }

    public enum BillStatus
    {
        Pending,
        PartiallyPaid,
        Paid
    }

    public class BillingDischarge
    {
        [Key]
        public string BillingDischargeId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public string PatientId { get; set; } = string.Empty;

        [Required]
        public string AdmissionId { get; set; } = string.Empty;

        public DischargeStatus Status { get; set; } = DischargeStatus.Active;

        public BillStatus BillStatus { get; set; } = BillStatus.Pending;

        public decimal TotalAmount { get; set; } = 0m;

        public decimal PaidAmount { get; set; } = 0m;

        public decimal BalanceAmount { get; set; } = 0m;

        public DateTime? DischargeDate { get; set; }

        // Links to related docs
        public string StatementId { get; set; } = string.Empty;
        public string InvoiceId { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
