using BlazorSugar.Common;

namespace BlazorSugar.Services;

/// <summary>
/// Represents a floating toast notification item.
/// </summary>
public class SugarToastModel
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Title { get; set; } = string.Empty;
    public string? Message { get; set; }
    public SugarColor Color { get; set; } = SugarColor.Accent;
    public SugarPlacement Placement { get; set; } = SugarPlacement.TopRight;
    public int DurationMs { get; set; } = 4000;
    public bool IsClosing { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? ActionText { get; set; }
    public Func<Task>? OnAction { get; set; }
}

/// <summary>
/// Contract for dispatching, tracking, and closing toast notifications.
/// </summary>
public interface ISugarToastService
{
    IReadOnlyList<SugarToastModel> ActiveToasts { get; }
    event Action? OnToastsChanged;

    string Show(SugarToastModel toast);
    string Show(string title, string? message = null, SugarColor color = SugarColor.Accent, SugarPlacement placement = SugarPlacement.TopRight, int durationMs = 4000);
    string Success(string title, string? message = null, SugarPlacement placement = SugarPlacement.TopRight, int durationMs = 4000);
    string Warning(string title, string? message = null, SugarPlacement placement = SugarPlacement.TopRight, int durationMs = 4000);
    string Danger(string title, string? message = null, SugarPlacement placement = SugarPlacement.TopRight, int durationMs = 4000);
    string Info(string title, string? message = null, SugarPlacement placement = SugarPlacement.TopRight, int durationMs = 4000);

    Task CloseAsync(string id);
    void ClearAll();
}

/// <summary>
/// Default thread-safe implementation of ISugarToastService for Blazor.
/// </summary>
public class SugarToastService : ISugarToastService
{
    private readonly List<SugarToastModel> _toasts = new();
    private readonly Lock _lock = new();

    public IReadOnlyList<SugarToastModel> ActiveToasts
    {
        get
        {
            lock (_lock)
            {
                return _toasts.ToList();
            }
        }
    }

    public event Action? OnToastsChanged;

    public string Show(SugarToastModel toast)
    {
        lock (_lock)
        {
            _toasts.Add(toast);
        }
        OnToastsChanged?.Invoke();

        if (toast.DurationMs > 0)
        {
            _ = ScheduleAutoCloseAsync(toast.Id, toast.DurationMs);
        }

        return toast.Id;
    }

    public string Show(string title, string? message = null, SugarColor color = SugarColor.Accent, SugarPlacement placement = SugarPlacement.TopRight, int durationMs = 4000)
    {
        return Show(new SugarToastModel
        {
            Title = title,
            Message = message,
            Color = color,
            Placement = placement,
            DurationMs = durationMs
        });
    }

    public string Success(string title, string? message = null, SugarPlacement placement = SugarPlacement.TopRight, int durationMs = 4000)
        => Show(title, message, SugarColor.Success, placement, durationMs);

    public string Warning(string title, string? message = null, SugarPlacement placement = SugarPlacement.TopRight, int durationMs = 4000)
        => Show(title, message, SugarColor.Warning, placement, durationMs);

    public string Danger(string title, string? message = null, SugarPlacement placement = SugarPlacement.TopRight, int durationMs = 4000)
        => Show(title, message, SugarColor.Danger, placement, durationMs);

    public string Info(string title, string? message = null, SugarPlacement placement = SugarPlacement.TopRight, int durationMs = 4000)
        => Show(title, message, SugarColor.Accent, placement, durationMs);

    private async Task ScheduleAutoCloseAsync(string id, int delayMs)
    {
        await Task.Delay(delayMs);
        await CloseAsync(id);
    }

    public async Task CloseAsync(string id)
    {
        SugarToastModel? toast;
        lock (_lock)
        {
            toast = _toasts.FirstOrDefault(t => t.Id == id);
            if (toast == null || toast.IsClosing) return;
            toast.IsClosing = true;
        }

        OnToastsChanged?.Invoke();

        await Task.Delay(200);

        lock (_lock)
        {
            _toasts.RemoveAll(t => t.Id == id);
        }

        OnToastsChanged?.Invoke();
    }

    public void ClearAll()
    {
        lock (_lock)
        {
            _toasts.Clear();
        }
        OnToastsChanged?.Invoke();
    }
}
