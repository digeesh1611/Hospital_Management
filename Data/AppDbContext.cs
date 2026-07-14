using Microsoft.EntityFrameworkCore;

 namespace CogMediHospitalManagementSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
           
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure entity relationships and constraints here if needed
            modelBuilder.Entity<Models.Patient>().HasData(
                new Models.Patient
                {
                    PatientId = "P001",
                    Name = "bhanu ",
                    Age = 30,
                    Gender = "Male",
                    Address = "123 Main St",
                    ContactNumber = "123-456-7890",
                    Status = "Active",
                    CreatedDate = new DateTime(2025, 01, 01)

                });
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

