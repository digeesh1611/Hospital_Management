using Microsoft.EntityFrameworkCore;

 namespace CogMediHospitalManagementSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
           
        }
        
        public DbSet<Models.Patient> Patients { get; set; } = null!;
        public DbSet<Models.TreatmentPlan> TreatmentPlans { get; set; } = null!;
        public DbSet<Models.PharmacyRecord> PharmacyRecords { get; set; } = null!;
        public DbSet<Models.DischargeRecord> DischargeRecords { get; set; } = null!;
        public DbSet<Models.EhrRecord> EhrRecords { get; set; } = null!;
        public DbSet<Models.User> Users { get; set; } = null!;
        public DbSet<Models.Admission> Admissions { get; set; } = null!;
        public DbSet<Models.BillingRecord> BillingRecords { get; set; } = null!;
    }
    
}

