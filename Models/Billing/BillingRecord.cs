using System;
using System.ComponentModel.DataAnnotations;

namespace CogMediHospitalManagementSystem.Models
{
    // Compatibility billing record used by legacy services
    public class BillingRecord
    {
        [Key]
        public string BillingRecordId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public string PatientId { get; set; } = string.Empty;

        // Charge breakdown
        public decimal ConsultationFee { get; set; } = 0m;
        public decimal LabCharges { get; set; } = 0m;
        public decimal MedicineCharges { get; set; } = 0m;
        public decimal RoomCharges { get; set; } = 0m;

        // Computed total
        public decimal TotalAmount => ConsultationFee + LabCharges + MedicineCharges + RoomCharges;

        // Payment state
        public string Status { get; set; } = "PENDING"; // PENDING, PAID

        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? PaymentDate { get; set; }

        // Discharge info
        public bool IsDischarged { get; set; } = false;
        public DateTime? DischargeDate { get; set; }
        public string DischargeRemarks { get; set; } = string.Empty;
    }
}
