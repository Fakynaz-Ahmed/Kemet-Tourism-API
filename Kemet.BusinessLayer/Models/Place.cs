using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kemet.BusinessLayer.Models
{
    public class Place
    {
        public int Id { get; set; }
        public int ServiceId { get; set; }
        public Service Service { get; set; } 
        public string? Location { get; set; }
        public int Order { get; set; }
        
    }
}