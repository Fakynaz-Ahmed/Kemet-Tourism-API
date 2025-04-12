using Kemet.BusinessLayer.Models;

namespace Kemet_Final_Project.DTOs
{
    public class RegisterProviderDTO : RegisterDTO
    {
        public string? CertificateTitle { get; set; }
        public string? CertificateImage { get; set; }

        public int? ExperienceYears { get; set; }
        public TimeSpan? WorkingStart { get; set; }
        public TimeSpan? WorkingEnd { get; set; }
        public IEnumerable<string>? WorkingDays { get; set; }
        public string? Documents { get; set; }
        public Kemet.BusinessLayer.Models.ServiceProvider? ServiceProvider { get; set; }
    }
}
