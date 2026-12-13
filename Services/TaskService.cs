using KeycloakTasks.Data;
using KeycloakTasks.Models;
using Microsoft.EntityFrameworkCore;

namespace KeycloakTasks.Services;

public class TaskService(AppDbContext db) : ITaskService
{
    public const int MaxTitleLength = 200;

    public async Task<IReadOnlyList<TaskItem>> GetTasksAsync(
        string userId,
        TaskFilter filter,
        CancellationToken cancellationToken = default)
    {
        var query = db.TaskItems
            .AsNoTracking()
            .Where(t => t.UserId == userId);

        query = filter switch
        {
            TaskFilter.Active => query.Where(t => !t.IsDone),
            TaskFilter.Completed => query.Where(t => t.IsDone),
            _ => query
        };

        return await query
            .OrderBy(t => t.IsDone)
            .ThenByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<TaskCounts> GetCountsAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        var tasks = db.TaskItems
            .AsNoTracking()
            .Where(t => t.UserId == userId);

        var total = await tasks.CountAsync(cancellationToken);
        var completed = await tasks.CountAsync(t => t.IsDone, cancellationToken);

        return new TaskCounts(total, total - completed, completed);
    }

    public async Task<TaskItem> AddAsync(
        string userId,
        string title,
        CancellationToken cancellationToken = default)
    {
        var task = new TaskItem
        {
            UserId = userId,
            Title = NormalizeTitle(title),
            CreatedAt = DateTime.UtcNow
        };

        db.TaskItems.Add(task);
        await db.SaveChangesAsync(cancellationToken);

        return task;
    }

    public async Task<bool> ToggleAsync(
        int id,
        string userId,
        CancellationToken cancellationToken = default)
    {
        var task = await FindAsync(id, userId, cancellationToken);
        if (task is null)
        {
            return false;
        }

        task.IsDone = !task.IsDone;
        await db.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> UpdateTitleAsync(
        int id,
        string userId,
        string title,
        CancellationToken cancellationToken = default)
    {
        var task = await FindAsync(id, userId, cancellationToken);
        if (task is null)
        {
            return false;
        }

        task.Title = NormalizeTitle(title);
        await db.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> DeleteAsync(
        int id,
        string userId,
        CancellationToken cancellationToken = default)
    {
        var task = await FindAsync(id, userId, cancellationToken);
        if (task is null)
        {
            return false;
        }

        db.TaskItems.Remove(task);
        await db.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<int> ClearCompletedAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        return await db.TaskItems
            .Where(t => t.UserId == userId && t.IsDone)
            .ExecuteDeleteAsync(cancellationToken);
    }

    private Task<TaskItem?> FindAsync(
        int id,
        string userId,
        CancellationToken cancellationToken) =>
        db.TaskItems.FirstOrDefaultAsync(
            t => t.Id == id && t.UserId == userId,
            cancellationToken);

    private static string NormalizeTitle(string title)
    {
        var normalized = title.Trim();

        if (normalized.Length == 0)
        {
            throw new ArgumentException("A task needs a title.", nameof(title));
        }

        if (normalized.Length > MaxTitleLength)
        {
            throw new ArgumentException(
                $"A task title cannot be longer than {MaxTitleLength} characters.",
                nameof(title));
        }

        return normalized;
    }
}
