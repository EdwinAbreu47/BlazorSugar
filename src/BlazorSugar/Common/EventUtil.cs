using Microsoft.AspNetCore.Components;

namespace BlazorSugar.Common;

/// <summary>
/// Utilidad de alto rendimiento para envolver manejadores de eventos en Blazor
/// que no modifican el estado visual y evitar llamadas automáticas a StateHasChanged().
/// Basado en las mejores prácticas de rendimiento de Blazor (.NET 10).
/// </summary>
public static class EventUtil
{
    public static Action AsNonRenderingEventHandler(Action callback)
        => new SyncReceiver(callback).Invoke;

    public static Action<TValue> AsNonRenderingEventHandler<TValue>(Action<TValue> callback)
        => new SyncReceiver<TValue>(callback).Invoke;

    public static Func<Task> AsNonRenderingEventHandler(Func<Task> callback)
        => new AsyncReceiver(callback).Invoke;

    public static Func<TValue, Task> AsNonRenderingEventHandler<TValue>(Func<TValue, Task> callback)
        => new AsyncReceiver<TValue>(callback).Invoke;

    private record SyncReceiver(Action Callback) : ReceiverBase
    {
        public void Invoke() => Callback();
    }

    private record SyncReceiver<T>(Action<T> Callback) : ReceiverBase
    {
        public void Invoke(T arg) => Callback(arg);
    }

    private record AsyncReceiver(Func<Task> Callback) : ReceiverBase
    {
        public Task Invoke() => Callback();
    }

    private record AsyncReceiver<T>(Func<T, Task> Callback) : ReceiverBase
    {
        public Task Invoke(T arg) => Callback(arg);
    }

    private record ReceiverBase : IHandleEvent
    {
        public Task HandleEventAsync(EventCallbackWorkItem item, object? arg)
            => item.InvokeAsync(arg);
    }
}
