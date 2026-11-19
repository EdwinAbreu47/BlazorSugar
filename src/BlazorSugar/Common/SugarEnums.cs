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
    Primary,
    Secondary,
    Accent,
    Success,
    Warning,
    Danger
}

/// <summary>
/// Variantes de Sparkline
/// </summary>
public enum SparklineVariant
{
    Line,
    Bar
}

/// <summary>
/// Orientación de gráficos de barras
/// </summary>
public enum ChartOrientation
{
    Vertical,
    Horizontal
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

/// <summary>
/// Screen placements for overlays, drawers, and notifications.
/// </summary>
public enum SugarPlacement
{
    TopRight,
    TopLeft,
    TopCenter,
    BottomRight,
    BottomLeft,
    BottomCenter
}

/// <summary>
/// Animation variants for badges and indicators.
/// </summary>
public enum SugarBadgeAnimation
{
    None,
    Pulse,
    Ping,
    Bounce
}
