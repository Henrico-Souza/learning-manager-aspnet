using Microsoft.EntityFrameworkCore;
using LearningManager.Api.Models.Entities;

namespace LearningManager.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<LearningItem> LearningItems => Set<LearningItem>();
    }
}