using System;
using System.ComponentModel.DataAnnotations;

namespace CogMediHospitalManagementSystem.Models
{
    public enum AppointmentStatus
    {
        Scheduled,
        CheckedIn,
        Completed,
        Cancelled
    }

    // Appointment scheduled via reception
    public class Appointment
    {
        [Key]
        public string AppointmentId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public string PatientId { get; set; } = string.Empty;

        public string PatientName { get; set; } = string.Empty;

        public DateTime AppointmentDateTime { get; set; } = DateTime.Now;

        public string Department { get; set; } = string.Empty;

        // Optional: assigned doctor
        public string DoctorId { get; set; } = string.Empty;
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;

        public string Notes { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}