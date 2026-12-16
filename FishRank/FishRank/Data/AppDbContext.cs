using FishRank.Models;
using Microsoft.EntityFrameworkCore;
using System.IO;

namespace FishRank.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Takmicenje> Takmicenja { get; set; }
        public DbSet<Takmicar> Takmicari { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string dbPath = Path.Combine(AppContext.BaseDirectory, "fishrank.db");
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }
    }
}