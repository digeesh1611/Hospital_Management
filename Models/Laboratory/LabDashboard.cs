using System.Collections.Generic;

namespace CogMediHospitalManagementSystem.Models
{
    public class LabDashboard
    {
        public List<LabOrder> PendingLabOrders { get; set; } = new();
        public List<LabOrder> CompletedTasks { get; set; } = new();
        public List<LabDiagnosis> RecentDiagnosis { get; set; } = new();
    }
}
