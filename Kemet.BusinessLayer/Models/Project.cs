using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kemet.BusinessLayer.Models
{
    public class Project
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        [StringLength(200)]
        public string Images { get; set; }

        [StringLength(2000)]
        public string? Description { get; set; }

        [Required]
        public DateTime UploadDate { get; set; } = DateTime.Now;

        // Navigation Property
        [ForeignKey("UserId")]
        public ApplicationUser User { get; set; }
    }
}