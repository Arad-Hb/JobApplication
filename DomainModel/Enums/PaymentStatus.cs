using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainModel.Models
{
    public enum PaymentStatus : byte
    {
        Pending = 0,
        Success = 1,
        Failed = 2,
        Canceled = 3
    }

}
