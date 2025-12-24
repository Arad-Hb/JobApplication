using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainModel.Models
{
    public class Payment
    {
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int PaymentMethodId { get; set; }

        public int? DiscountCodeId { get; set; }

        [Required]
        public int Amount { get; set; } // مبلغ نهایی بعد از تخفیف

        [Required]
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

        [StringLength(200)]
        public string TrackingCode { get; set; }

        [StringLength(200)]
        public string GatewayTransactionId { get; set; } // شماره تراکنش درگاه

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? PaidAt { get; set; }


        public virtual User User { get; set; }
        public virtual PaymentMethod PaymentMethod { get; set; }
        public virtual DiscountCode DiscountCode { get; set; }
    }
}
