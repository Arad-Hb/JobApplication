using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainModel.Enums
{
    public enum RoleType : byte
    {
        Employee = 1,
        Employer = 2,
        Admin = 3,
        Author = 4,
        Visitor = 5
    }

}
