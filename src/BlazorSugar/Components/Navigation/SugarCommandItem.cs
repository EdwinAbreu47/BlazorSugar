using Microsoft.AspNetCore.Components;

namespace BlazorSugar.Components.Navigation;

public class SugarCommandItem
{
    public string Title { get; set; } = string.Empty;
    public string? Shortcut { get; set; }
    public RenderFragment? Icon { get; set; }
    public EventCallback OnExecute { get; set; }
}
