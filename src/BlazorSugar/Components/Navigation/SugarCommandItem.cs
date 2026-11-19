using Microsoft.AspNetCore.Components;

namespace BlazorSugar.Components.Navigation;

public class SugarCommandItem
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Category { get; set; }
    public string? Shortcut { get; set; }
    public RenderFragment? Icon { get; set; }
    public EventCallback OnExecute { get; set; }

    public SugarCommandItem() { }

    public SugarCommandItem(string id, string title, string? category = null, string? shortcut = null, EventCallback onExecute = default)
    {
        Id = id;
        Title = title;
        Category = category;
        Shortcut = shortcut;
        OnExecute = onExecute;
    }
}
