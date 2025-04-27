using System.ComponentModel.DataAnnotations;

namespace Kemet_Final_Project.DTOs
{
    public class ProjectCreateDto
    {
        [StringLength(200)]
        public string? Images { get; set; }
        [StringLength(2000)]
        public string? Description { get; set; }
    }
}
