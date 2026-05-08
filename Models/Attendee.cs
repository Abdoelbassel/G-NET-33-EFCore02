using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp32.Models
{
    public class Attendee
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string? Email { get; set; }

        public ICollection<Event> Events { get; set; } = new HashSet<Event>();

        public Badge Badge { get; set; } = default!;

    }
}
