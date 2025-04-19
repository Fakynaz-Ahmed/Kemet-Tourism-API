using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Kemet.BusinessLayer.Models
{
    public class Post
    {
        [Key]
        public int Id { get; set; }

        public string UserId { get; set; }
        [ForeignKey("UserId")]
        public ApplicationUser User { get; set; }

        [StringLength(500)]
        public string Title { get; set; }

        [StringLength(2000)]
        public string Content { get; set; }

        public DateTime PostDate { get; set; } = DateTime.Now;
        public ICollection<Reply> Replies { get; set; } = new HashSet<Reply>();
    }
}
