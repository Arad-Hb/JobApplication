using DomainModel.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;


namespace JobApplication.Models
    {
        public class RegisterViewModel
        {
            [Required]
            [EmailAddress]
            [Display(Name = "ایمیل")]
            public string Email { get; set; }

            [Required]
            [StringLength(100, ErrorMessage = "{0} باید حداقل {2} کاراکتر باشد.", MinimumLength = 6)]
            [DataType(DataType.Password)]
            [Display(Name = "رمز عبور")]
            public string Password { get; set; }

            [DataType(DataType.Password)]
            [Display(Name = "تکرار رمز عبور")]
            [Compare("Password", ErrorMessage = "رمز عبور و تکرار آن یکسان نیست.")]
            public string ConfirmPassword { get; set; }

            [Required]
            [Display(Name = "نام")]
            public string FirstName { get; set; }

            [Required]
            [Display(Name = "نام خانوادگی")]
            public string LastName { get; set; }

            [Required]
            [Display(Name = "نقش کاربر")]
            public RoleType RoleType { get; set; }
        }
    }
