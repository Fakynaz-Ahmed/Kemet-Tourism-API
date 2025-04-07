
using System.ComponentModel.DataAnnotations.Schema;

namespace Kemet.BusinessLayer.Models
{
    public class UserLanguage
    {
        [ForeignKey("User")]
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public Language Language { get; set; }

    }
}
