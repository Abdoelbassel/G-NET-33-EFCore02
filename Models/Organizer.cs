using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace ConsoleApp32.Models
{
    public  class Organizer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? CompanyName { get; set; }
        public bool IsVerified { get; set; } = default!;

        [InverseProperty(nameof(Event.Organizer))]

        public ICollection<Event> Events { get; set; } = new HashSet<Event>();

    }
}
