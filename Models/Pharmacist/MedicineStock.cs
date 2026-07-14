using System;
using System.ComponentModel.DataAnnotations;

namespace CogMediHospitalManagementSystem.Models
{
    public enum MedicineStockStatus
    {
        IN_STOCK,
        LOW_STOCK,
        NO_STOCK
    }

    public class MedicineStock
    {
        [Key]
        public string MedicineId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public string MedicineName { get; set; } = string.Empty;

        public int StockLevel { get; set; } = 0;

        public MedicineStockStatus Status { get; set; } = MedicineStockStatus.NO_STOCK;

        public string Notes { get; set; } = string.Empty;

        public DateTime LastUpdated { get; set; } = DateTime.Now;
    }
}
