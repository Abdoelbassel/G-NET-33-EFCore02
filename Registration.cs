using ConsoleApp32.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp32
{
    public class Registration
    {
        public int EventId { get; set; }
        //public ICollection<Event> Events { get; set; } = new HashSet<Event>();
        public Event Event { get; set; } = default!;
        public int AttendeeId { get; set; }
        //public ICollection<Attendee> Attendees { get; set; } = new HashSet<Attendee>();
        public Attendee Attendee { get; set; } = default!;
    }
}
