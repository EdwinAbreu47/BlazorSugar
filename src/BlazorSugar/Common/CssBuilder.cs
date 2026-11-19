using System.Text;

namespace BlazorSugar.Common;

/// <summary>
/// High-performance class builder for constructing Tailwind CSS class strings cleanly.
/// </summary>
public struct CssBuilder
{
    private StringBuilder? _stringBuilder;

    public static CssBuilder Default(string? value = null)
    {
        var builder = new CssBuilder();
        if (!string.IsNullOrWhiteSpace(value))
        {
            builder.AddClass(value);
        }
        return builder;
    }

    public CssBuilder AddClass(string? value, bool when = true)
    {
        if (when && !string.IsNullOrWhiteSpace(value))
        {
            _stringBuilder ??= new StringBuilder(64);
            if (_stringBuilder.Length > 0)
            {
                _stringBuilder.Append(' ');
            }
            _stringBuilder.Append(value.Trim());
        }
        return this;
    }

    public string Build() => _stringBuilder?.ToString() ?? string.Empty;

    public override string ToString() => Build();
}
