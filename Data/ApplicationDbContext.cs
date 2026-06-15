
using GeoNexusApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GeoNexusApi.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
    public DbSet<Entity> Entities { get; set; }
    public DbSet<Relationship> Relationships { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Define the "Nexus" - One entity can have many relationships
        modelBuilder.Entity<Relationship>()
        .HasOne(r => r.SourceEntity)
        .WithMany(e => e.OutboundRelationships)
        .HasForeignKey(r => r.SourceEntityId);

        modelBuilder.Entity<Relationship>()
        .HasOne(r => r.TargetEntity)
        .WithMany(e => e.InboundRelationships)
        .HasForeignKey(r => r.TargetEntityId);
    }
}