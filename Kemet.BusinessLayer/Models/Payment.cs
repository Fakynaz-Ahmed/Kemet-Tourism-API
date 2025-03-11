using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Kemet.BusinessLayer.Models
{
    public class Payment
    {
        [Key]
        public int Id { get; set; }

        public int BookingID { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal TotalPrice { get; set; }
        public int PaymentMethodId { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public DateTime PaymentDate { get; set; }

        public int StatusId { get; set; }

        //context.Paymets.iclude("PaymentMethod").tolist()
        //context.Paymets.iclude(q=> q.PaymentMethod).tolist()

        /*
         
         1 - Visa
         2 - Meesa
         3 - Master
         
         
         */


        //User
        //Payment
        //PaymentMethod
    }
}
