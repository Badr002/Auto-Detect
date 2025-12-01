using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using AutoDetect.Shared.Models;

namespace AutoDetect.Shared.Data
{
    /// <summary>
    /// Entity Framework DbContext for AutoDetect application
    /// Manages database operations and relationships
    /// </summary>
    public class AutoDetectDbContext : DbContext
    {
        public AutoDetectDbContext() : base()
        {
        }

        public AutoDetectDbContext(DbContextOptions<AutoDetectDbContext> options) : base(options)
        {
        }

        // DbSets for all entities
        public DbSet<User> Users { get; set; }
        public DbSet<BugReport> BugReports { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<TicketComment> TicketComments { get; set; }
        public DbSet<WorkflowLog> WorkflowLogs { get; set; }
        public DbSet<AuditTrail> AuditTrails { get; set; }
        public DbSet<AIAgentConfig> AIAgentConfigs { get; set; }
        public DbSet<NotificationSettings> NotificationSettings { get; set; }
        public DbSet<PerformanceMetric> PerformanceMetrics { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=AutoDetectDB;Trusted_Connection=true;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User relationships
            modelBuilder.Entity<User>()
                .HasMany(u => u.ReportedBugs)
                .WithOne(b => b.ReportedByUser)
                .HasForeignKey(b => b.ReportedBy)
                .OnDelete(DeleteBehavior.Restrict);

            // BugReport relationships
            modelBuilder.Entity<BugReport>()
                .HasMany(b => b.Tickets)
                .WithOne(t => t.Bug)
                .HasForeignKey(t => t.BugId)
                .OnDelete(DeleteBehavior.Cascade);

            // Ticket relationships
            modelBuilder.Entity<Ticket>()
                .HasMany(t => t.Comments)
                .WithOne(c => c.Ticket)
                .HasForeignKey(c => c.TicketId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes for performance
            modelBuilder.Entity<BugReport>()
                .Property(b => b.Status)
                .IsRequired();

            modelBuilder.Entity<Ticket>()
                .Property(t => t.TicketNumber)
                .IsRequired();

            // Apply precision to decimal fields
            modelBuilder.Entity<BugReport>()
                .Property(b => b.ConfidenceScore)
                .HasPrecision(5, 2);

            modelBuilder.Entity<Ticket>()
                .Property(t => t.AutomationScore)
                .HasPrecision(5, 2);

            modelBuilder.Entity<PerformanceMetric>()
                .Property(p => p.Value)
                .HasPrecision(18, 2);
        }

        public override int SaveChanges()
        {
            // Update timestamps on save
            var entries = ChangeTracker.Entries();
            foreach (var entry in entries)
            {
                var entity = entry.Entity;
                if (entity is User user)
                    user.UpdatedAt = DateTime.UtcNow;
                else if (entity is BugReport bug)
                    bug.UpdatedAt = DateTime.UtcNow;
                else if (entity is Ticket ticket)
                    ticket.UpdatedAt = DateTime.UtcNow;
                else if (entity is AIAgentConfig config)
                    config.UpdatedAt = DateTime.UtcNow;
            }

            return base.SaveChanges();
        }
    }
}
