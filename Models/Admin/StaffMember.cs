using System;
using System.ComponentModel.DataAnnotations;

namespace CogMediHospitalManagementSystem.Models
{
    public class StaffMember
    {
        [Key]
        public string StaffId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string FullName { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty; // admin, doctor, receptionist, etc.

        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
        public DateTime HiredDate { get; set; } = DateTime.Now;
    }
}