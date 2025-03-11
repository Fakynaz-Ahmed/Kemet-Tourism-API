
namespace Kemet.BusinessLayer.Models
{
    public class UserLanguage
    {
        public string UserId { get; set; }
        public Language Language { get; set; }
        public ApplicationUser User { get; set; }

    }
}
