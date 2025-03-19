
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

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

        public Status? Status { get; set; }

        public int? ExperienceYears { get; set; }
        public TimeSpan? WorkingStart { get; set; }
        public TimeSpan? WorkingEnd { get; set; }

        public DateTime? LastSeen { get; set; }

        public DateTime? CreateAt { get; set; }
        public string WorkingDays { get; set; }
        public string Documents { get; set; }
        public ServiceProvider ServiceProvider { get; set; }

        [ForeignKey("Approved")]
        public int? ApprovedBy { get; set; }
        public ApplicationUser Approved { get; set; }
        public ICollection<ApplicationUser> ApprovedUsers { get; set; } = new List<ApplicationUser>();

        public ICollection<UserLanguage> Languages { get; set; } = new List<UserLanguage>();

        public ICollection<Service> ApprovedServices { get; set; } = new HashSet<Service>();
        public ICollection<Service> ProvidedServices { get; set; } = new HashSet<Service>();
        public ICollection<UserLanguage> UserLanguages { get; set; } = new HashSet<UserLanguage>();

        public ICollection<Chat> TouristChats { get; set; } = new HashSet<Chat>();

        public ICollection<Chat> UserChats { get; set; } = new HashSet<Chat>();
       // public virtual ICollection<Review> Reviews{ get; set; } = new HashSet<Review>();
        public ICollection<Post> Posts { get; set; } = new HashSet<Post>();
        public ICollection<CustomerSupportInquiry> CustomerSupportInquiries{ get; set; } = new HashSet<CustomerSupportInquiry>();
        
        public ICollection<Booking> Bookings{ get; set; } = new HashSet<Booking>();

    }
}