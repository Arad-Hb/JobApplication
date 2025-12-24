using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainModel.Enums
{
    public enum JobType : byte
    {
        Unknown = 0,
        FullTime = 1,
        PartTime = 2,
        Contract = 3,
        Internship = 4,
        Freelance = 5,
        Remote = 6
    }

}
