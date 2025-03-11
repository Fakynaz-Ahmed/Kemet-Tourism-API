
using Microsoft.AspNetCore.Identity;

namespace Kemet.BusinessLayer.Models
{
    public class ApplicationUser : IdentityUser
    {
   
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Bio { get; set; }
        public string Country { get; set; }
        public string SSN { get; set; }
        public string CertificateTitle { get; set; }
        public string CertificateImage { get; set; }

        public int? StatusId { get; set; }
        public Status Status { get; set; }

        public int? ExperienceYears { get; set; }
        public TimeSpan? WorkingStart { get; set; }
        public TimeSpan? WorkingEnd { get; set; }

        public DateTime? LastSeen { get; set; }

        public DateTime? CreateAt { get; set; }
        public string WorkingDays { get; set; }
        public string Documents { get; set; }
        
        public int? ApprovedBy { get; set; }        
        public ApplicationUser Approved{ get; set; }
        public ICollection<ApplicationUser> ApprovedUsers { get; set; } = new List<ApplicationUser>();

        public ICollection<UserLanguage> Languages { get; set; } = new List<UserLanguage>();

        public ServiceProvider ServiceProvider { get; set; }

        public ICollection<Service> Services { get; set; }
    }
}