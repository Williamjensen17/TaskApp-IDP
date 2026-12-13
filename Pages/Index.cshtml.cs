using KeycloakTasks.Extensions;
using KeycloakTasks.Models;
using KeycloakTasks.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KeycloakTasks.Pages;

[Authorize]
public class IndexModel(ITaskService tasks) : PageModel
{
    public string DisplayName { get; private set; } = string.Empty;

    public IReadOnlyList<TaskItem> Tasks { get; private set; } = [];

    public int TotalCount { get; private set; }

    public int ActiveCount { get; private set; }

    public int CompletedCount { get; private set; }

    [BindProperty(SupportsGet = true)]
    public TaskFilter Filter { get; set; } = TaskFilter.All;

    [BindProperty(SupportsGet = true)]
    public int? EditId { get; set; }

    [BindProperty]
    public string NewTaskTitle { get; set; } = string.Empty;

    [BindProperty]
    public string? EditTitle { get; set; }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        await LoadAsync(cancellationToken);
    }

    public async Task<IActionResult> OnPostAddAsync(CancellationToken cancellationToken)
    {
        var title = NewTaskTitle?.Trim() ?? string.Empty;

        if (title.Length == 0)
        {
            ModelState.AddModelError(nameof(NewTaskTitle), "Give your task a title.");
        }
        else if (title.Length > TaskService.MaxTitleLength)
        {
            ModelState.AddModelError(
                nameof(NewTaskTitle),
                $"Keep the title under {TaskService.MaxTitleLength} characters.");
        }

        if (!ModelState.IsValid)
        {
            await LoadAsync(cancellationToken);
            return Page();
        }

        await tasks.AddAsync(User.GetUserId(), title, cancellationToken);

        return RedirectToPage(new { filter = TaskFilter.All });
    }

    public async Task<IActionResult> OnPostToggleAsync(
        int id,
        CancellationToken cancellationToken)
    {
        await tasks.ToggleAsync(id, User.GetUserId(), cancellationToken);

        return RedirectToPage(new { filter = Filter });
    }

    public async Task<IActionResult> OnPostEditAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var title = EditTitle?.Trim() ?? string.Empty;

        if (title.Length == 0)
        {
            ModelState.AddModelError(nameof(EditTitle), "A task needs a title.");
        }
        else if (title.Length > TaskService.MaxTitleLength)
        {
            ModelState.AddModelError(
                nameof(EditTitle),
                $"Keep the title under {TaskService.MaxTitleLength} characters.");
        }

        if (!ModelState.IsValid)
        {
            EditId = id;
            await LoadAsync(cancellationToken);
            return Page();
        }

        await tasks.UpdateTitleAsync(id, User.GetUserId(), title, cancellationToken);

        return RedirectToPage(new { filter = Filter });
    }

    public async Task<IActionResult> OnPostDeleteAsync(
        int id,
        CancellationToken cancellationToken)
    {
        await tasks.DeleteAsync(id, User.GetUserId(), cancellationToken);

        return RedirectToPage(new { filter = Filter });
    }

    public async Task<IActionResult> OnPostClearCompletedAsync(
        CancellationToken cancellationToken)
    {
        await tasks.ClearCompletedAsync(User.GetUserId(), cancellationToken);

        return RedirectToPage(new { filter = Filter });
    }

    private async Task LoadAsync(CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var counts = await tasks.GetCountsAsync(userId, cancellationToken);

        DisplayName = User.GetDisplayName();
        Tasks = await tasks.GetTasksAsync(userId, Filter, cancellationToken);
        TotalCount = counts.Total;
        ActiveCount = counts.Active;
        CompletedCount = counts.Completed;
    }
}
