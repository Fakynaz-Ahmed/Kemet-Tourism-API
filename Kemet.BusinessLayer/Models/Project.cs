using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kemet.BusinessLayer.Models
{
    public class Project
    {
        public int Id { get; set; }

        [ForeignKey("User")]
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
        
        
        [StringLength(200)]
        public string? Images { get; set; }

        [StringLength(2000)]
        public string? Description { get; set; }

        public DateTime UploadDate { get; set; } = DateTime.Now;

    }
}