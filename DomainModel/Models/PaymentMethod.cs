using DomainModel.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainModel.Models
{
    public class PaymentMethod
    {
        public int Id { get; set; }

        [Required]
        public PaymentType PaymentType { get; set; } = PaymentType.Unknown;

        [StringLength(300)]
        public string Description { get; set; }

        public bool IsActive { get; set; } = true;

        public virtual ICollection<Payment> Payments { get; set; }
    }
}
