using Microsoft.AspNetCore.Components;

namespace BlazorSugar.Common;

/// <summary>
/// Base class for all BlazorSugar components, providing standard HTML attributes,
/// Tailwind class composability, and WAI-ARIA states.
/// </summary>
public abstract class SugarComponentBase : ComponentBase
{
    [Parameter]
    public string? Id { get; set; }

    [Parameter]
    public string? Class { get; set; }

    [Parameter]
    public string? Style { get; set; }

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    public ElementReference Element { get; protected set; }

    /// <summary>
    /// Helper to convert SugarRadius enum to Tailwind class.
    /// </summary>
    protected static string GetRadiusClass(SugarRadius radius) => radius switch
    {
        SugarRadius.None => "rounded-none",
        SugarRadius.Xs => "rounded-xs",
        SugarRadius.Sm => "rounded-sm",
        SugarRadius.Md => "rounded-md",
        SugarRadius.Lg => "rounded-lg",
        SugarRadius.Xl => "rounded-xl",
        SugarRadius.Full => "rounded-full",
        _ => "rounded-xl"
    };

    /// <summary>
    /// Helper to convert SugarSize enum to size classes.
    /// </summary>
    protected static string GetSizePaddingClass(SugarSize size) => size switch
    {
        SugarSize.Xs => "px-2 py-1 text-xs",
        SugarSize.Sm => "px-2.5 py-1.5 text-xs font-medium",
        SugarSize.Md => "px-4 py-2 text-sm font-medium",
        SugarSize.Lg => "px-5 py-2.5 text-base font-medium",
        SugarSize.Xl => "px-6 py-3 text-lg font-semibold",
        _ => "px-4 py-2 text-sm font-medium"
    };
}
