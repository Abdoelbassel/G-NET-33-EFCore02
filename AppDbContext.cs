using ConsoleApp32.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp32
{
    public class AppDbContext : DbContext
    {
        
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=MyAssignment2;Trusted_Connection=true;trustservercertificate=true;");
        }

        public DbSet<Models.Organizer> Organizers { get; set; } = default!;
        public DbSet<Models.OrganizedProfile> OrganizedProfiles { get; set; } = default!;
        //public DbSet<Models.Address> Addresses { get; set; } = default!;
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            // Registration 
            modelBuilder.Entity<Registration>()
                .HasKey(pk => new { pk.EventId, pk.AttendeeId });

            modelBuilder.Entity<Registration>()
                .HasOne(r => r.Event)
                .WithMany()
                .HasForeignKey(r => r.EventId);

            modelBuilder.Entity<Registration>()
                .HasOne(r => r.Attendee)
                .WithMany()
                .HasForeignKey(r => r.AttendeeId);

            
            //modelBuilder.Entity<Registration>()
        }
    }
}
