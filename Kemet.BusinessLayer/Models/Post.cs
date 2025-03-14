using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Kemet.BusinessLayer.Models
{
    public class Post
    {
        [Key]
        public int Id { get; set; }

        public string? UserId { get; set; }
        [ForeignKey("UserId")]
        public ApplicationUser User { get; set; }

        [StringLength(2000)]
        public string ContentPost { get; set; }

        public DateTime PostDate { get; set; } = DateTime.Now;

        public ICollection<Seen> Seens { get; set; } = new HashSet<Seen>();
        public ICollection<Reaction> Reactions { get; set; } = new HashSet<Reaction>();
        public ICollection<Reply> Replies { get; set; } = new HashSet<Reply>();
    }
}
