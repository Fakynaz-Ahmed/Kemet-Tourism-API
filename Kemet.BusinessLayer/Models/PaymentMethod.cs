using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Kemet.BusinessLayer.Models
{
    public class PaymentMethod
    {
        [Key]
        public int PaymentMethodId { get; set; }

        [Required]
        [MaxLength(50)]
        public string PaymentType { get; set; }

        public ICollection<Payment> Payments { get; set; } = new HashSet<Payment>();

        //context.PaymentMethod.iclude("Payments").tolist()
        //context.PaymentMethod.iclude(q=> q.Payments).tolist()
    }
}
