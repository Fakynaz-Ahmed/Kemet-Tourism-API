
namespace Kemet.BusinessLayer.Models
{
    public class Service
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public ServiceType ServiceType { get; set; }
    }
}
