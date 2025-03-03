using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace newMVC_Revision.Models
{
    public class CommunityPost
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
