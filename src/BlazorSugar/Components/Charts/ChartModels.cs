namespace BlazorSugar.Components.Charts;

/// <summary>
/// Representa un punto de datos individual en un gráfico de BlazorSugar.
/// </summary>
public class ChartDataPoint
{
    public string Label { get; set; } = string.Empty;
    public double Value { get; set; }
    public string? SecondaryLabel { get; set; }
    public string? Color { get; set; }

    public ChartDataPoint() { }

    public ChartDataPoint(string label, double value, string? secondaryLabel = null, string? color = null)
    {
        Label = label;
        Value = value;
        SecondaryLabel = secondaryLabel;
        Color = color;
    }
}

/// <summary>
/// Representa una serie de datos para gráficos multi-serie (como líneas y barras agrupadas).
/// </summary>
public class ChartSeries
{
    public string Name { get; set; } = string.Empty;
    public List<double> Data { get; set; } = new();
    public string? Color { get; set; }
    public bool ShowArea { get; set; } = true;

    public ChartSeries() { }

    public ChartSeries(string name, IEnumerable<double> data, string? color = null, bool showArea = true)
    {
        Name = name;
        Data = data.ToList();
        Color = color;
        ShowArea = showArea;
    }
}
