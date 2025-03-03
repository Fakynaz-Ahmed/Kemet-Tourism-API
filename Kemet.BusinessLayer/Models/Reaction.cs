using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KemetModels
{
    public class Reaction
    {
        public int Id { get; set; }
        public ReactionType Type { get; set; }  //enum to store react values 
        public int? UserId { get; set; }
        public User User { get; set; }
        public int? PostId { get; set; }
        public Post Post { get; set; }
        public int? ReplyId { get; set; }
        public Reply Reply { get; set; }
    }
}
