using LearningManager.Api.Models.Entities;

namespace LearningManager.Api.Repositories.Interfaces
{
    public interface ILearningRepo
    {
        Task<List<LearningItem>> GetAllAsync();
        Task<LearningItem?> GetByIdAsync(int id);
        Task AddAsync(LearningItem item);
        Task UpdateAsync(LearningItem item);
        Task DeleteAsync(LearningItem item);
    }
}