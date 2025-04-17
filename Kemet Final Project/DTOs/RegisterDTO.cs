using Kemet.BusinessLayer.Models;
using System.ComponentModel.DataAnnotations;

namespace Kemet_Final_Project.DTOs
{
    public class RegisterDTO
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public Country Country { get; set; }

        public string SSN { get; set; }

        [Required]
        public string UserName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [Phone]
        public string PhoneNumber { get; set; }

        [Required]
        [MinLength(6)]
        public string Password { get; set; }
    }

}

