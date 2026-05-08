using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ConsoleApp32.Models
{
    public class Badge
    {
        [Key]
        public int Id { get; set; }
        public int BadgeNumber { get; set; }
        public DateTime Date { get; set; }

        [ForeignKey(nameof(Attendee))]
        public int AttendeeId { get; set; }
        public Attendee Attendee { get; set; } = default!;
    }
}
