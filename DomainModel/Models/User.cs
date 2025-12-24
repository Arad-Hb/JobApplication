using DomainModel.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DomainModel.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required, StringLength(450)]
        public string IdentityUserId { get; set; }

        [Required, StringLength(100)]
        public string FirstName { get; set; }

        [Required, StringLength(100)]
        public string LastName { get; set; }

        [StringLength(10)]
        public string NationalCode { get; set; }

        public DateTime? BirthDate { get; set; }

        [Required]
        public Gender Gender { get; set; } = Gender.Unknown;

        [Required]
        public RoleType RoleType { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [StringLength(200)]
        public string Slug { get; set; }

        public virtual ICollection<Company> Companies { get; set; }
        public virtual ICollection<Resume> Resumes { get; set; }
        public virtual ICollection<JobApplication> JobApplications { get; set; }
        public virtual ICollection<Post> Posts { get; set; }
        public virtual ICollection<Notification> Notifications { get; set; }
        public virtual ICollection<Comment> Comments { get; set; }
        public virtual ICollection<Payment> Payments { get; set; }
        public virtual ICollection<SavedJob> SavedJobs { get; set; }
    }
}
