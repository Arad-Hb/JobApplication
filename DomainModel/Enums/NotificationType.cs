using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainModel.Enums
{
    public enum NotificationType : byte
    {
        Unknown = 0,

        // اعلان‌های مربوط به کاربر
        AccountCreated = 1,
        PasswordChanged = 2,
        ProfileUpdated = 3,

        // اعلان‌های مربوط به شغل
        NewJobPosted = 10,
        JobApplicationSubmitted = 11,
        JobApplicationAccepted = 12,
        JobApplicationRejected = 13,

        // اعلان‌های مربوط به پرداخت
        PaymentSuccess = 20,
        PaymentFailed = 21,
        SubscriptionExpired = 22,

        // اعلان‌های عمومی
        SystemMessage = 30,
        Reminder = 31,
        Alert = 32
    }

}
