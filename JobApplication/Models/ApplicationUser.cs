using DomainModel.Enums;
using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace JobApplication.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }

        public int? DomainUserId { get; set; }

        // نقش تجاری (Business Role)
        public RoleType RoleType { get; set; }

    }
}