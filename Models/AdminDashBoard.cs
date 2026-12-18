using System.ComponentModel.DataAnnotations;

namespace ASPCoreProjectHospital.Models
{
    public class AdminDashBoard
    {
        public int TotalPatients { get; set; }
        public int TotalDoctors { get; set; }
        public int TotalAppointments { get; set; }
        public int TotalDepartments { get; set; }
        public List<DepartmentCard> Departments { get; set; } = new();
    }

    public class DepartmentCard
    {
        public int DepId { get; set; }
        public string? DepartmentName { get; set; }
        public int DoctorCount { get; set; }
    }

    public class DoctorDetails
    {
        public int DoctorId { get; set; }
        public string? DoctorName { get; set; }
        public string? Qualification { get; set; }
        public string? Experience { get; set; }
        public decimal Fee { get; set; }
        public string? Photo { get; set; }
        public int Age { get; set; }
        public string? DepartmentName { get; set; }
    }

    public class DepartmentDoctors
    {
        public int DepId { get; set; }
        public string? DepartmentName { get; set; }
        public List<DoctorDetails> Doctors { get; set; } = new();
    }
    public class PatientDetails
    {
        public int PatientId { get; set; }
        public string? PatientName { get; set; }
        public DateTime? DOB { get; set; }
        public string? Gender { get; set; }
        public string? BloodGroup { get; set; }
        public string? Address { get; set; }
        public int Age { get; set; }
        public int TotalAppointments { get; set; }
        public string? Doctors { get; set; }
    }
    public class DoctorSchedule
    {
        public int DId { get; set; }
        public int TId { get; set; }
        public string? DoctorName { get; set; }
        public TimeSpan StartTime { get; set; } = new TimeSpan(9, 0, 0);
        public TimeSpan EndTime { get; set; } = new TimeSpan(17, 0, 0);
        public TimeSpan? BreakStart { get; set; }
        public TimeSpan? BreakEnd { get; set; }
        public int SlotMinutes { get; set; } = 30;

        public List<TimeSlot> Slots { get; set; } = new();
    }

    public class TimeSlot
    {
        public int TId { get; set; }
        public TimeSpan SlotStart { get; set; }
        public TimeSpan SlotEnd { get; set; }
        public bool IsBooked { get; set; }
    }
}