using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainModel.Models
{
    public class SavedJob
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int JobId { get; set; }

        [Required]
        public DateTime SavedAt { get; set; } = DateTime.Now;

        public virtual User User { get; set; }
        public virtual Job Job { get; set; }

        
    }


}
