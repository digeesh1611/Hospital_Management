using System;
using System.ComponentModel.DataAnnotations;

namespace CogMediHospitalManagementSystem.Models
{
    public class Department
    {
        [Key]
        public string DepartmentId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public string Name { get; set; } = string.Empty;

        // Optional head of department
        public string HeadStaffId { get; set; } = string.Empty;

        public string ContactExtension { get; set; } = string.Empty;
    }
}