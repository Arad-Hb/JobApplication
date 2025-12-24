using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainModel.Models
{
    public class Company
    {
        public int Id { get; set; }

        [Required]
        public int EmployerUserId { get; set; }

        public int CityId { get; set; }

        [Required, StringLength(200)]
        public string Name { get; set; }

        [StringLength(500)]
        public string LogoUrl { get; set; }

        public string Description { get; set; }

        [StringLength(300)]
        public string Website { get; set; }

        [StringLength(500)]
        public string Address { get; set; }

        public int? EstablishedYear { get; set; }

        [Required, StringLength(200)]
        public string Slug { get; set; }

        [StringLength(160)]
        public string MetaDescription { get; set; }

        [StringLength(200)]
        public string MetaTitle { get; set; }

        public bool IndexPage { get; set; } = true;

        public virtual User Employer { get; set; }
        public virtual City City { get; set; }
        public virtual ICollection<Job> Jobs { get; set; }
    }
}
