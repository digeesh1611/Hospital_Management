using System.Collections.Generic;

namespace CogMediHospitalManagementSystem.Models
{
    public class BillingDashboard
    {
        // Key metrics
        public decimal TotalRevenueCollected { get; set; } = 0m;
        public int PendingInvoices { get; set; } = 0;
        public int SettledAccounts { get; set; } = 0;

        // Patient accounts & discharge log
        public List<PatientAccount> PatientAccounts { get; set; } = new();

        // Quick access lists
        public List<StatementOfCharges> RecentStatements { get; set; } = new();
        public List<Invoice> RecentInvoices { get; set; } = new();
    }
}
