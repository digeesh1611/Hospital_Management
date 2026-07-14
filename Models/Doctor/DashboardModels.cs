using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CogMediHospitalManagementSystem.Models.Doctor
{
    // A compact representation of a patient shown in queues and lists
    public class PatientQueueItem
    {
        [Key]
        public string PatientId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty; // e.g., "ADMITTED", "CRITICAL"
        public DateTime AdmittedAt { get; set; } = DateTime.Now;
        public string Ward { get; set; } = string.Empty;
        public string BedNumber { get; set; } = string.Empty;
    }

    // Aggregated dashboard model for doctor UI
    public class DoctorDashboard
    {
        // Metrics
        public int PatientsInQueue { get; set; }
        public int ActiveCases { get; set; }
        public int PrescriptionsActive { get; set; }
        public int AdmittedPatients { get; set; }

        // Clinical examination queue
        public List<PatientQueueItem> ClinicalExaminationQueue { get; set; } = new();

        // Recently admitted patients
        public List<PatientQueueItem> RecentAdmissions { get; set; } = new();

        // Recent activity logs for the doctor
        public List<string> RecentActivities { get; set; } = new();
    }

}
