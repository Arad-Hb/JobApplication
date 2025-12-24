using DomainModel.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainModel.Models
{
    public class Job
    {
        public int Id { get; set; }

        [Required]
        public int CompanyId { get; set; }

        [Required]
        public int CategoryId { get; set; }

        public int CityId { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; }

        public string Description { get; set; }

        public int? MinSalary { get; set; }
        public int? MaxSalary { get; set; }

        [Required]
        public JobType JobType { get; set; }

        [Required]
        public ExperienceLevel ExperienceLevel { get; set; }

        [Required]
        public EducationLevel EducationLevel { get; set; }
       
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        [Required, StringLength(200)]
        public string Slug { get; set; }

        [StringLength(160)]
        public string MetaDescription { get; set; }

        [StringLength(200)]
        public string MetaTitle { get; set; }

        public bool IndexPage { get; set; } = true;


        public virtual City City { get; set; }
        public virtual Category Category { get; set; }
        public virtual Company Company { get; set; }
        public virtual ICollection<SavedJob> SavedJobs { get; set; }
        public virtual ICollection<JobApplication> Applications { get; set; }
    }
}
