using Bunit;
using BlazorSugar.Components.Overlays;
using Microsoft.AspNetCore.Components;
using Xunit;

namespace BlazorSugar.Tests;

public class OverlaysTests : BunitContext
{
    [Fact]
    public void SugarModal_RendersTitleAndContentWhenOpen()
    {
        var cut = Render<SugarModal>(parameters => parameters
            .Add(p => p.IsOpen, true)
            .Add(p => p.Title, "Confirm Action")
            .AddChildContent("<p>Are you sure?</p>")
        );

        Assert.Contains("Confirm Action", cut.Markup);
        Assert.Contains("Are you sure?", cut.Markup);
    }

    [Fact]
    public void SugarModal_HidesContentWhenClosed()
    {
        var cut = Render<SugarModal>(parameters => parameters
            .Add(p => p.IsOpen, false)
            .Add(p => p.Title, "Hidden Modal")
        );

        Assert.DoesNotContain("Hidden Modal", cut.Markup);
    }

    [Fact]
    public void SugarDrawer_RendersTitleAndContentWhenOpen()
    {
        var cut = Render<SugarDrawer>(parameters => parameters
            .Add(p => p.IsOpen, true)
            .Add(p => p.Title, "Settings Drawer")
            .Add(p => p.Placement, "right")
            .AddChildContent("<p>Drawer body</p>")
        );

        Assert.Contains("Settings Drawer", cut.Markup);
        Assert.Contains("Drawer body", cut.Markup);
    }

    [Fact]
    public void SugarTooltip_RendersChildAndTooltipText()
    {
        var cut = Render<SugarTooltip>(parameters => parameters
            .Add(p => p.Text, "Helpful hint")
            .AddChildContent("<button>Hover me</button>")
        );

        Assert.Contains("Hover me", cut.Markup);
        Assert.Contains("Helpful hint", cut.Markup);
    }

    [Fact]
    public void SugarPopover_RendersTriggerText()
    {
        var cut = Render<SugarPopover>(parameters => parameters
            .Add(p => p.TriggerText, "Open Popover")
            .Add(p => p.Title, "Popover Title")
            .Add(p => p.IsOpen, true)
            .Add(p => p.PopContent, (RenderFragment)(b => b.AddContent(0, "Popover details")))
        );

        Assert.Contains("Open Popover", cut.Markup);
        Assert.Contains("Popover Title", cut.Markup);
        Assert.Contains("Popover details", cut.Markup);
    }
}
