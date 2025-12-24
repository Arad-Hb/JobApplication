using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainModel.Enums
{
    public enum Status : byte
    {
        Unknown = 0,   // حالت پیش‌فرض

        Sent = 1,      // ارسال شده
        Seen = 2,      // دیده شده
        Rejected = 3,  // رد شده
        Accepted = 4   // پذیرفته شده
    }
}
