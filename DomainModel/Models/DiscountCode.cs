using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainModel.Models
{
    public class DiscountCode
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string Code { get; set; }

        public int Percentage { get; set; } 

        public int MaxUsage { get; set; }
        public int UsedCount { get; set; }

        public DateTime ExpireAt { get; set; }

        public bool IsActive { get; set; } = true;

 
        public virtual ICollection<Payment> Payments { get; set; }
    }
}
