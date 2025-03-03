using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace KemetModels
{
    public class Seen
    {
        public int Id { get; set; }
        public int UserId { get; set; }  //It depends on "Users" table
        public User User { get; set; }
        public int PostId { get; set; }  //It depends on "CommunityPosts" table
        public Post Post { get; set; }
       
    }
}
