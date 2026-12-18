namespace ASPCoreProjectHospital.Models
{
    public class DoctorRegistration
    {
        public int DId {  get; set; }
        public int DepId { get; set; }
        public string? DoctorName { get; set; }
        public string? DQualification { get; set; }
        public int DExperiance {  get; set; }
        public string? Fee { get; set; }
        public string? DPhoto { get; set; }
        public int DAge { get; set; }
        public string? DUsername { get; set; }
        public string? DPassword { get; set; }
        public IFormFile? PhotoFile { get; set; }
    }
}
