using DomainModel.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainModel.Models
{
    public class JobApplication
    {
        public int Id { get; set; }

        [Required]
        public int JobId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int ResumeId { get; set; }

        public string Message { get; set; }

        [Required]
        public Status Status { get; set; } = Status.Sent;

        public DateTime CreatedAt { get; set; } = DateTime.Now;


        public virtual Job Job { get; set; }
        public virtual User User { get; set; }
        public virtual Resume Resume { get; set; }
    }
}
