using Bunit;
using BlazorSugar.Components.Data;
using Xunit;

namespace BlazorSugar.Tests;

public class DataTests : BunitContext
{
    [Fact]
    public void SugarAvatar_RendersInitialsWhenNoImage()
    {
        var cut = Render<SugarAvatar>(parameters => parameters
            .Add(p => p.Initials, "EA")
        );

        Assert.Contains("EA", cut.Markup);
    }

    [Fact]
    public void SugarKpi_RendersTitleValueAndPrefix()
    {
        var cut = Render<SugarKpi>(parameters => parameters
            .Add(p => p.Title, "Monthly Revenue")
            .Add(p => p.Value, 12500)
            .Add(p => p.Prefix, "$")
            .Add(p => p.Trend, 14.5)
        );

        Assert.Contains("Monthly Revenue", cut.Markup);
        Assert.Contains("$", cut.Markup);
        Assert.Contains("14.5", cut.Markup);
    }

    [Fact]
    public void SugarTable_RendersCompoundRowsAndCells()
    {
        var cut = Render<SugarTable>(parameters => parameters
            .AddChildContent(builder =>
            {
                builder.OpenComponent<SugarTableHeader>(0);
                builder.AddAttribute(1, "ChildContent", (Microsoft.AspNetCore.Components.RenderFragment)(b =>
                {
                    b.OpenComponent<SugarTableColumn>(0);
                    b.AddAttribute(1, "ChildContent", (Microsoft.AspNetCore.Components.RenderFragment)(c => c.AddContent(0, "Name")));
                    b.CloseComponent();
                }));
                builder.CloseComponent();

                builder.OpenComponent<SugarTableBody>(2);
                builder.AddAttribute(3, "ChildContent", (Microsoft.AspNetCore.Components.RenderFragment)(b =>
                {
                    b.OpenComponent<SugarTableRow>(0);
                    b.AddAttribute(1, "ChildContent", (Microsoft.AspNetCore.Components.RenderFragment)(r =>
                    {
                        r.OpenComponent<SugarTableCell>(0);
                        r.AddAttribute(1, "ChildContent", (Microsoft.AspNetCore.Components.RenderFragment)(c => c.AddContent(0, "BlazorSugar")));
                        r.CloseComponent();
                    }));
                    b.CloseComponent();
                }));
                builder.CloseComponent();
            })
        );

        Assert.Contains("Name", cut.Markup);
        Assert.Contains("BlazorSugar", cut.Markup);
    }

    [Fact]
    public void SugarChatMessage_RendersContent()
    {
        var cut = Render<SugarChatMessage>(parameters => parameters
            .Add(p => p.Sender, "Assistant")
            .AddChildContent("Hello from BlazorSugar!")
        );

        Assert.Contains("Assistant", cut.Markup);
        Assert.Contains("Hello from BlazorSugar!", cut.Markup);
    }
}
