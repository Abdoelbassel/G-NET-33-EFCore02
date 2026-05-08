using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Cryptography;
using System.Text;

namespace ConsoleApp32.Models
{
    public class OrganizedProfile
    {
        public int OrganizedProfileId { get; set; }
        public string? Bio { get; set; }
        public string? Website { get; set; }
        public string? URL { get; set; }

        [ForeignKey(nameof(Organizer))]
        public int OrganizerId { get; set; }
        public Organizer Organizer { get; set; } = default!;
    }
}
