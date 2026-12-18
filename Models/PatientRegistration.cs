using System.Security.Cryptography.X509Certificates;

namespace ASPCoreProjectHospital.Models
{
    public class PatientRegistration
    {
        public int PId { get; set; }
        public string? PatientName { get; set; }
        public int PAge { get; set; }
        public string? PGender { get; set; }
        public DateTime PDOB { get; set; }
        public string? PBloodGroup { get; set; }
        public string? PAddress { get; set; }
        public string? PUsername { get; set; }
        public string? PPassword {  get; set; }
    }
}
