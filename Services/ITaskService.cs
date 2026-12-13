using KeycloakTasks.Models;

namespace KeycloakTasks.Services;

public interface ITaskService
{
    Task<IReadOnlyList<TaskItem>> GetTasksAsync(
        string userId,
        TaskFilter filter,
        CancellationToken cancellationToken = default);

    Task<TaskCounts> GetCountsAsync(
        string userId,
        CancellationToken cancellationToken = default);

    Task<TaskItem> AddAsync(
        string userId,
        string title,
        CancellationToken cancellationToken = default);

    Task<bool> ToggleAsync(
        int id,
        string userId,
        CancellationToken cancellationToken = default);

    Task<bool> UpdateTitleAsync(
        int id,
        string userId,
        string title,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(
        int id,
        string userId,
        CancellationToken cancellationToken = default);

    Task<int> ClearCompletedAsync(
        string userId,
        CancellationToken cancellationToken = default);
}
