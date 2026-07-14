using System.Collections.Generic;

namespace CogMediHospitalManagementSystem.Models
{
    public class AdminDashboard
    {
        public int TotalStaff { get; set; }
        public int ActiveDepartments { get; set; }
        public int TotalPatients { get; set; }

        public List<StaffMember> StaffMembers { get; set; } = new();
        public List<Department> Departments { get; set; } = new();
        public List<AuditLog> RecentAudits { get; set; } = new();
    }
}