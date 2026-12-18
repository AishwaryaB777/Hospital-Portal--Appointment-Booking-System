namespace ASPCoreProjectHospital.Models
{
    public class PatientAppointment
    {
        public int AppointmentId { get; set; }
        public string? DoctorName { get; set; }
        public string? DepartmentName { get; set; }
        public string? Reason { get; set; }
        public int Status { get; set; }              // 1 Booked, 2 Completed, 3 Cancelled
        public DateTime SlotDate { get; set; }
        public TimeSpan SlotStart { get; set; }
        public TimeSpan SlotEnd { get; set; }
    }

    public class MyConsultation
    {
        public string? DoctorName { get; set; }
        public string? Diagnosis { get; set; }
        public string? Notes { get; set; }
        public string? Prescription { get; set; }
        public DateTime? FollowUpDate { get; set; }
    }
}