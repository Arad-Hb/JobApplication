using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DomainModel.Models
{
    public class Post
    {
        public int Id { get; set; }

        [Required]
        public int AuthorUserId { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        [StringLength(300)]
        public string CoverImageUrl { get; set; }

        [Required, StringLength(200)]
        public string Slug { get; set; }

        [StringLength(160)]
        public string MetaDescription { get; set; }

        [StringLength(200)]
        public string MetaTitle { get; set; }
        public bool IndexPage { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }


        public virtual User Author { get; set; }
        public virtual ICollection<Comment> Comments { get; set; }
    }
}
