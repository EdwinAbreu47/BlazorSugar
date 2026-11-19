using BlazorSugar.Common;
using Microsoft.JSInterop;

namespace BlazorSugar.Services;

public interface ISugarThemeService
{
    SugarTheme CurrentTheme { get; }
    event Action<SugarTheme>? OnThemeChanged;
    Task SetThemeAsync(SugarTheme theme);
    Task ToggleDarkLightAsync();
    Task InitializeAsync();
}

public class SugarThemeService : ISugarThemeService
{
    private readonly IJSRuntime _jsRuntime;
    private SugarTheme _currentTheme = SugarTheme.System;

    public SugarTheme CurrentTheme => _currentTheme;
    public event Action<SugarTheme>? OnThemeChanged;

    public SugarThemeService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public async Task InitializeAsync()
    {
        try
        {
            var raw = await _jsRuntime.InvokeAsync<string>("SugarRuntime.getTheme");
            _currentTheme = raw switch
            {
                "dark" => SugarTheme.Dark,
                "light" => SugarTheme.Light,
                "glass" => SugarTheme.Glass,
                _ => SugarTheme.System
            };
            OnThemeChanged?.Invoke(_currentTheme);
        }
        catch (JSException)
        {
            // Prerendering fallback
        }
    }

    public async Task SetThemeAsync(SugarTheme theme)
    {
        _currentTheme = theme;
        var themeName = theme switch
        {
            SugarTheme.Dark => "dark",
            SugarTheme.Light => "light",
            SugarTheme.Glass => "glass",
            _ => "system"
        };

        try
        {
            await _jsRuntime.InvokeVoidAsync("SugarRuntime.setTheme", themeName);
        }
        catch (JSException)
        {
            // Prerendering fallback
        }

        OnThemeChanged?.Invoke(_currentTheme);
    }

    public async Task ToggleDarkLightAsync()
    {
        var next = _currentTheme == SugarTheme.Dark ? SugarTheme.Light : SugarTheme.Dark;
        await SetThemeAsync(next);
    }
}
