using System.Collections.Generic;

namespace CogMediHospitalManagementSystem.Models
{
    public class PharmacistDashboard
    {
        public int TotalMedicineStock { get; set; }
        public int DispensedToday { get; set; }
        public int PendingPrescriptions { get; set; }

        // The dispensing queue
        public List<PharmacyRecord> PrescriptionDispensingQueue { get; set; } = new();

        // Inventory
        public List<MedicineStock> MedicineStockInventory { get; set; } = new();
    }
}
