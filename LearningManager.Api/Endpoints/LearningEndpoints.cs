using Microsoft.EntityFrameworkCore;
using LearningManager.Api.Repositories;
using LearningManager.Api.Repositories.Interfaces;
using LearningManager.Api.Models.Entities;

namespace LearningManager.Api.Endpoints;

public static class LearningEndpoints
{
    public static void MapLearningEndpoints(this WebApplication app)
    {
        app.MapGet("/api/learningitems", async (ILearningRepo repo) =>
        {
            return await repo.GetAllAsync();
        });

        app.MapGet("/api/learningitems/{id}", async (int id, ILearningRepo repo) =>
        {
            var item = await repo.GetByIdAsync(id);
            return item is null ? Results.NotFound() : Results.Ok(item);
        });

        app.MapPost("/api/learningitems", async (LearningItem item, ILearningRepo repo) =>
        {
            await repo.AddAsync(item);
            return Results.Created($"/api/learningitems/{item.Id}", item);
        });

        app.MapPut("/api/learningitems/{id}", async (int id, LearningItem updatedItem, ILearningRepo repo) =>
        {
            var item = await repo.GetByIdAsync(id);
            if (item is null) return Results.NotFound();

            item.Title = updatedItem.Title;
            item.Description = updatedItem.Description;
            item.IsCompleted = updatedItem.IsCompleted;

            await repo.UpdateAsync(item);
            return Results.NoContent();
        });

        app.MapDelete("/api/learningitems/{id}", async (int id, ILearningRepo repo) =>
        {
            var item = await repo.GetByIdAsync(id);
            if (item is null) return Results.NotFound();

            await repo.DeleteAsync(item);
            return Results.NoContent();
        });
    }
}

