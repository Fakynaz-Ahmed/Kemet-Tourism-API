using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Kemet.BusinessLayer.Models
{
    public class Post
    {
        [Key]
        public int Id { get; set; }
        public int? UserId { get; set; }

        [StringLength(2000)]
        public string ContentPost { get; set; }

        public DateTime PostDate { get; set; } = DateTime.Now;

        //[ForeignKey("UserId")]
        //public virtual User User { get; set; }
    }
}
