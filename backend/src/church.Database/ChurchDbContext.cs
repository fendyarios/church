using System.Diagnostics;
using church.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace church.Database;

public class ChurchDbContext(DbContextOptions<ChurchDbContext> options) : DbContext(options)
{
    public DbSet<Church> Churches { get; set; }

    public DbSet<Room> Rooms { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Room>()
            .HasOne(m => m.Church)
            .WithMany(t => t.Rooms)
            .HasForeignKey(m => m.ChurchId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}