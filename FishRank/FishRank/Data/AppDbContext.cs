using FishRank.Models;
using Microsoft.EntityFrameworkCore;

namespace FishRank.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Takmicenje> Takmicenja { get; set; }
        public DbSet<Takmicar> Takmicari { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=fishrank.db");
        }
    }
}