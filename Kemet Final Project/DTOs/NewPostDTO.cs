
using System.ComponentModel.DataAnnotations;

namespace Kemet_Final_Project.DTOs
{
    public class NewPostDTO
    {
        [StringLength(2000)]
        public string Content { get; set; }
        public string Title { get; set; }
    }
}
