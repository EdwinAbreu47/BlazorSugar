namespace BlazorSugar.Common;

/// <summary>
/// Visual variants matching the BlazorSugar semantic design system.
/// </summary>
public enum SugarVariant
{
    Primary,
    Secondary,
    Tertiary,
    Outline,
    Ghost,
    Danger,
    DangerSoft
}

/// <summary>
/// Size options for controls and typography.
/// </summary>
public enum SugarSize
{
    Xs,
    Sm,
    Md,
    Lg,
    Xl
}

/// <summary>
/// Corner radius options.
/// </summary>
public enum SugarRadius
{
    None,
    Xs,
    Sm,
    Md,
    Lg,
    Xl,
    Full
}

/// <summary>
/// Semantic colors.
/// </summary>
public enum SugarColor
{
    Default,
    Accent,
    Success,
    Warning,
    Danger
}

/// <summary>
/// Layout orientation.
/// </summary>
public enum SugarOrientation
{
    Horizontal,
    Vertical
}

/// <summary>
/// Supported visual themes.
/// </summary>
public enum SugarTheme
{
    System,
    Light,
    Dark,
    Glass
}
