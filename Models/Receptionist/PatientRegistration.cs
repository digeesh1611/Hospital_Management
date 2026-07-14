using System;
using System.ComponentModel.DataAnnotations;

namespace CogMediHospitalManagementSystem.Models
{
    // Represents a patient registration record created at reception
    public class PatientRegistration
    {
        [Key]
        public string RegistrationId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public string PatientId { get; set; } = string.Empty;

        [Required]
        public string PatientName { get; set; } = string.Empty;

        public int Age { get; set; }
        public string Gender { get; set; } = string.Empty;

        public string ContactNumber { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        // Who registered the patient at reception
        public string RegisteredBy { get; set; } = string.Empty;

        public DateTime RegisteredAt { get; set; } = DateTime.Now;
    }
}