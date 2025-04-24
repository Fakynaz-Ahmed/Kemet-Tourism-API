
using System.ComponentModel.DataAnnotations;

namespace Kemet.BusinessLayer.Models
{
    public class UserConnetion
    {
        [Key]
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
        public string ConnetionId { get; set; }
    }
}
