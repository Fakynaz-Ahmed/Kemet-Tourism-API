using System.ComponentModel.DataAnnotations;

namespace Kemet_Final_Project.DTOs
{
    public class AddReplyDTO
    {
        public int PostId { get; set; }


        [StringLength(2000)]
        public string Content { get; set; }
    }
}
