using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainModel.Enums
{
    public enum PaymentType : byte
    {
        Unknown = 0,       // حالت پیش‌فرض یا نامشخص
        Online = 1,        // پرداخت آنلاین از طریق درگاه بانکی
        Cash = 2,          // پرداخت نقدی
        BankTransfer = 3,  // انتقال بانکی (کارت به کارت / حواله)
        Wallet = 4,        // پرداخت از کیف پول داخلی سیستم
        Subscription = 5   // پرداخت بابت اشتراک یا پلن ویژه
    }
}
