using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainModel.Enums
{
    public enum EducationLevel : byte
    {
        Unknown = 0,          // حالت پیش‌فرض یا نامشخص

        HighSchool = 1,       // دیپلم
        Diploma = 2,          // فوق دیپلم
        Bachelor = 3,         // کارشناسی
        Master = 4,           // کارشناسی ارشد
        Doctorate = 5,        // دکتری
        PostDoctorate = 6     // پسادکتری / پژوهشگر
    }
}
