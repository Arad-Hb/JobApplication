using DomainModel.Enums;
using JobApplication.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.Owin;
using Owin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


[assembly: OwinStartup(typeof(JobApplication.Startup))]
namespace JobApplication
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
            CreateDefaultRolesAndUsers();
        }

        private void CreateDefaultRolesAndUsers()
        {
            using (var context = new ApplicationDbContext())
            {
                var roleManager = new RoleManager<IdentityRole>(
                    new RoleStore<IdentityRole>(context));

                // نقش‌های پیش‌فرض مطابق RoleTypeEnum
                string[] roleNames = { "Admin", "Visitor", "Employee", "Employer", "Customer" };

                foreach (var roleName in roleNames)
                {
                    if (!roleManager.RoleExists(roleName))
                    {
                        var role = new IdentityRole(roleName);
                        roleManager.Create(role);
                    }
                }

                // ساخت کاربر Admin پیش‌فرض
                var userManager = new UserManager<ApplicationUser>(
                    new UserStore<ApplicationUser>(context));

                var adminEmail = "habashiarad@gmail.com";
                var adminUser = userManager.FindByName(adminEmail);

                if (adminUser == null)
                {
                    adminUser = new ApplicationUser
                    {
                        UserName = adminEmail,
                        Email = adminEmail,
                        FullName = "System Admin",
                        RoleType = RoleType.Admin // مقداردهی Enum
                    };

                    var result = userManager.Create(adminUser, "369852147"); // پسورد قوی‌تر انتخاب کن

                    if (result.Succeeded)
                    {
                        userManager.AddToRole(adminUser.Id, "Admin");
                    }
                }
            }
        }

    }

}