using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Models
{
    public class FreelancerJobs
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; }
        public int JobId { get; set; }

        public int? StatusId { get; set; }

        public DateTime? AssignedDate { get; set; }

        //user
        //job
        //status

    }
}
