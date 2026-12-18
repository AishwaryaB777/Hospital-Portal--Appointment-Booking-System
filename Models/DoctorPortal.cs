namespace ASPCoreProjectHospital.Models
{

        public class AppointmentRow
        {
            public int AppointmentId { get; set; }
            public string? PatientName { get; set; }
            public int Age { get; set; }
            public string? Gender { get; set; }
            public string? Reason { get; set; }
            public int Status { get; set; }              
            public TimeSpan SlotStart { get; set; }
            public TimeSpan SlotEnd { get; set; }
        }

        public class VisitHistory
        {
            public DateTime SlotDate { get; set; }
            public string? DoctorName { get; set; }
            public string? DepartmentName { get; set; }
            public string? Reason { get; set; }
            public string? Diagnosis { get; set; }
            public string? Notes { get; set; }
            public string? Prescription { get; set; }
            public DateTime? FollowUpDate { get; set; }
        }

        // Everything the consultation page shows and saves
        public class ConsultPage
        {
            public int AppointmentId { get; set; }
            public int PId { get; set; }
            public string? PatientName { get; set; }
            public DateTime? DOB { get; set; }
            public int Age { get; set; }
            public string? Gender { get; set; }
            public string? BloodGroup { get; set; }
            public string? Address { get; set; }
            public string? Reason { get; set; }
            public int Status { get; set; }
            public DateTime SlotDate { get; set; }
            public TimeSpan SlotStart { get; set; }
            public TimeSpan SlotEnd { get; set; }

            // the doctor's form
            public string? Diagnosis { get; set; }
            public string? Notes { get; set; }
            public string? Prescription { get; set; }
            public DateTime? FollowUpDate { get; set; }

            public List<VisitHistory> History { get; set; } = new();

            // notes can't be written for cancelled or future appointments
            public bool CanWrite => Status != 3 && SlotDate.Date <= DateTime.Today;
        }

        public class ChangeLogin
        {
            public string? CurrentPassword { get; set; }
            public string? NewUsername { get; set; }
            public string? NewPassword { get; set; }
            public string? ConfirmPassword { get; set; }
        }
}
