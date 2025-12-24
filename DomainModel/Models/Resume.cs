using DomainModel.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainModel.Models
{
    public class Resume
    {
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; }

        public string AboutMe { get; set; }
        [Required]
        public EducationLevel EducationLevel { get; set; } = EducationLevel.Unknown;

        public DateTime LastUpdate { get; set; } = DateTime.Now;

        [StringLength(200)]
        public string Slug { get; set; }


        public virtual User User { get; set; }

        public virtual ICollection<JobApplication> JobApplications { get; set; }

        public virtual ICollection<ResumeSkill> ResumeSkills { get; set; }
    }
}
