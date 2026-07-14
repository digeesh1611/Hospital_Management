using System.Collections.Generic;

namespace CogMediHospitalManagementSystem.Models
{
    public class ReceptionDashboard
    {
        public int TodayAdmissions { get; set; }
        public int WaitingPatients { get; set; }
        public int PendingAppointments { get; set; }
        public int TotalRegisteredPatients { get; set; }

        // Quick lists
        public List<PatientRegistration> RecentRegistrations { get; set; } = new();
        public List<Appointment> UpcomingAppointments { get; set; } = new();
    }
}