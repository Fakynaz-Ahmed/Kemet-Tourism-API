
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kemet.BusinessLayer.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? Bio { get; set; }
        public Country Country { get; set; }
        public string SSN { get; set; }
        public string? ProfilePicture { get; set; }
        public string? CertificateTitle { get; set; }
        public string? CertificateImage { get; set; }

        public Status? Status { get; set; }

        public int? ExperienceYears { get; set; }
        public TimeSpan? WorkingStart { get; set; }
        public TimeSpan? WorkingEnd { get; set; }

        public DateTime? LastSeen { get; set; }

        public DateTime? CreateAt { get; set; } = DateTime.Now;
        public string? WorkingDays { get; set; }
        public string? Documents { get; set; }
        public ServiceProvider? ServiceProvider { get; set; }

        [ForeignKey("Approved")]
        public string? ApprovedBy { get; set; }
        public ApplicationUser Approved { get; set; }

        public UserConnetion UserConnetion { get; set; }
        public ICollection<ApplicationUser> ApprovedUsers { get; set; } = new List<ApplicationUser>();

        //public ICollection<Service> ApprovedServices { get; set; } = new HashSet<Service>();
        public ICollection<Service> ProvidedServices { get; set; } = new HashSet<Service>();
        public ICollection<UserLanguage> UserLanguages { get; set; } = new HashSet<UserLanguage>();

        public ICollection<Chat> SenderChats { get; set; } = new HashSet<Chat>();

        public ICollection<Chat> ReceiverChats { get; set; } = new HashSet<Chat>();
        // public virtual ICollection<Review> Reviews{ get; set; } = new HashSet<Review>();
        public ICollection<Post> Posts { get; set; } = new HashSet<Post>();

        public ICollection<Booking> Bookings { get; set; } = new HashSet<Booking>();
        public ICollection<Project> Projects { get; set; } = new HashSet<Project>();
        public ICollection<Payment> Payments { get; set; } = new HashSet<Payment>();

    }
}