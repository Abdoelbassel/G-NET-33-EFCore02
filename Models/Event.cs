using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ConsoleApp32.Models
{
    public class Event
    {
        public int EventId { get; set; }
        public string? Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int MaxAttendees { get; set; }

        [ForeignKey(nameof(Organizer))]
        public int OrganizerId { get; set; }

        [InverseProperty(nameof(Organizer.Events))]
        public Organizer Organizer { get; set; } = default!;
        public ICollection<Attendee> Attendees { get; set; } = new HashSet<Attendee>();

        public Event? ParentEvent { get; set; }

        public ICollection<Event> Sessions { get; set; } = new HashSet<Event>();

        public int? ParentEventId {  get; set; }


    }
}
