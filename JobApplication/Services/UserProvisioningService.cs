using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DomainModel.Enums;
using DomainModel.Models;
using JobApplication.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin;
using System.Threading.Tasks;
using DataAccess;



namespace JobApplication.Services
{
    public class UserProvisioningService
    {
        private readonly ApplicationUserManager _userManager;
        private readonly DomainDbContext _domain;

        public UserProvisioningService(ApplicationUserManager userManager, DomainDbContext domain)
        {
            _userManager = userManager;
            _domain = domain;
        }

        public async Task<int> CreateUserAsync(
            string email, string password, string firstName, string lastName, RoleType roleType)
        {
            // 1. ساخت ApplicationUser (Identity)
            var appUser = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = $"{firstName} {lastName}",
                RoleType = roleType
            };

            var result = await _userManager.CreateAsync(appUser, password);
            if (!result.Succeeded)
                return -1;

            // 2. ساخت User (DomainModel)
            var domainUser = new User
            {
                IdentityUserId = appUser.Id,
                FirstName = firstName,
                LastName = lastName,
                RoleType = roleType
            };

            _domain.Users.Add(domainUser);
            _domain.SaveChanges();

            // 3. اتصال دو طرفه
            appUser.DomainUserId = domainUser.Id;
            await _userManager.UpdateAsync(appUser);

            return domainUser.Id;
        }
    }
}
