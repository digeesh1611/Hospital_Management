using System;
using System.ComponentModel.DataAnnotations;

namespace CogMediHospitalManagementSystem.Models
{
    public enum PaymentStatus
    {
        Pending,
        Paid
    }

    public class Invoice
    {
        [Key]
        public string InvoiceId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public string InvoiceNumber { get; set; } = string.Empty;

        [Required]
        public string PatientId { get; set; } = string.Empty;

        [Required]
        public string AdmissionId { get; set; } = string.Empty;

        // Optional patient display fields
        public string PatientName { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Gender { get; set; } = string.Empty;

        public decimal PhysicianConsultationFees { get; set; } = 0m;
        public decimal DiagnosticLaboratoryCharges { get; set; } = 0m;
        public decimal PrescribedPharmacyCharges { get; set; } = 0m;
        public decimal RoomRentWardCharges { get; set; } = 0m;

        public decimal TotalStatementCharges { get; set; } = 0m;

        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;

        public DateTime GeneratedDate { get; set; } = DateTime.Now;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
