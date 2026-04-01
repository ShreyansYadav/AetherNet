using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using AetherNet.Models;

namespace AetherNet.Services
{
    public class AetherNetDbContext : DbContext
    {
        public DbSet<SavedMessage> SavedMessages { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string dbPath = Path.Combine(
                FileSystem.AppDataDirectory,
                "aethernet.db"
            );

            optionsBuilder.UseSqlite($"Filename={dbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SavedMessage>()
                .HasKey(m => m.Id);

            modelBuilder.Entity<SavedMessage>()
                .Property(m => m.SavedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        }
    }
}