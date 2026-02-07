using Microsoft.EntityFrameworkCore;
using LearningManager.Api.Models.Entities;
using LearningManager.Api.Data;
using LearningManager.Api.Repositories.Interfaces;

namespace LearningManager.Api.Repositories
{
    public class LearningRepo : ILearningRepo
    {
        private readonly AppDbContext _context;

        public LearningRepo(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<LearningItem>> GetAllAsync()
            => await _context.LearningItems.ToListAsync();

        public async Task<LearningItem?> GetByIdAsync(int id)
            => await _context.LearningItems.FindAsync(id);

        public async Task AddAsync(LearningItem item)
        {
            _context.LearningItems.Add(item);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(LearningItem item)
        {
            _context.LearningItems.Update(item);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(LearningItem item)
        {
            _context.LearningItems.Remove(item);
            await _context.SaveChangesAsync();
        }


    }
}