using System;
using System.ComponentModel.DataAnnotations;

namespace CogMediHospitalManagementSystem.Models
{
    public class EhrRecord
    {
        [Key]
        public string EhrId { get; set; } = Guid.NewGuid().ToString();
        public string PatientId { get; set; } = string.Empty;
        public string Diagnosis { get; set; } = string.Empty;
        public string DoctorNotes { get; set; } = string.Empty;
        public DateTime VisitDate { get; set; } = DateTime.Now;
        public string DoctorName { get; set; } = string.Empty;
    }
}
