using DomainModel.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainModel.Models
{
    public class Notification
    {
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; }

        public string Message { get; set; }

        [Required]
        public NotificationType Type { get; set; } = NotificationType.Unknown;

        [Required]
        public Status Status { get; set; } = Status.Sent;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual User User { get; set; }
    }
}
