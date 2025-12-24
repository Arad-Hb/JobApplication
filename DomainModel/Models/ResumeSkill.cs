using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainModel.Models
{
    public class ResumeSkill
    {
        [Key, Column(Order = 1)]
        public int ResumeId { get; set; }

        [Key, Column(Order = 2)]
        public int SkillId { get; set; }

        public virtual Resume Resume { get; set; }
        public virtual Skill Skill { get; set; }
    }
}
