using System;
using System.ComponentModel.DataAnnotations;

namespace CogMediHospitalManagementSystem.Models
{
    public class LabDiagnosis
    {
        [Key]
        public string DiagnosisId { get; set; } = Guid.NewGuid().ToString();
        public string PatientId { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public DateTime DiagnosisDate { get; set; } = DateTime.Now;
        public string DiagnosisSummary { get; set; } = string.Empty;
    }
}
