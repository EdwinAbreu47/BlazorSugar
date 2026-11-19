using Bunit;
using BlazorSugar.Common;
using BlazorSugar.Components.Buttons;
using BlazorSugar.Components.Layout;
using BlazorSugar.Components.Feedback;
using BlazorSugar.Components.Forms;
using Microsoft.AspNetCore.Components;
using Xunit;

namespace BlazorSugar.Tests;

public class ComponentTests : BunitContext
{
    [Fact]
    public void CssBuilder_ConstructsCleanString()
    {
        var result = CssBuilder.Default("btn")
            .AddClass("btn-primary", true)
            .AddClass("btn-disabled", false)
            .AddClass("shadow-lg")
            .Build();

        Assert.Equal("btn btn-primary shadow-lg", result);
    }

    [Fact]
    public void SugarButton_RendersPrimaryVariantWithCorrectClasses()
    {
        var cut = Render<SugarButton>(parameters => parameters
            .Add(p => p.Variant, SugarVariant.Primary)
            .Add(p => p.Text, "Click Me")
        );

        var button = cut.Find("button");
        Assert.Contains("bg-accent", button.ClassName);
        Assert.Contains("text-accent-foreground", button.ClassName);
        Assert.Contains("Click Me", cut.Markup);
    }

    [Fact]
    public void SugarButton_FiresClickEvent()
    {
        var clicked = false;
        var cut = Render<SugarButton>(parameters => parameters
            .Add(p => p.Text, "Submit")
            .Add(p => p.OnClick, () => { clicked = true; })
        );

        cut.Find("button").Click();
        Assert.True(clicked);
    }

    [Fact]
    public void SugarCard_RendersTitleAndContent()
    {
        var cut = Render<SugarCard>(parameters => parameters
            .Add(p => p.Title, "Card Title")
            .Add(p => p.Subtitle, "Card Subtitle")
            .AddChildContent("<p>Inner Content</p>")
        );

        Assert.Contains("Card Title", cut.Markup);
        Assert.Contains("Card Subtitle", cut.Markup);
        Assert.Contains("Inner Content", cut.Markup);
    }

    [Fact]
    public void SugarBadge_RendersDotAndContent()
    {
        var cut = Render<SugarBadge>(parameters => parameters
            .Add(p => p.IsDot, true)
            .Add(p => p.Color, SugarColor.Success)
            .AddChildContent("<button>Action</button>")
        );

        var dot = cut.Find("span");
        Assert.Contains("bg-success", dot.ClassName);
        Assert.Contains("rounded-full", dot.ClassName);
    }

    [Fact]
    public void SugarAlert_RendersSeverityStyle()
    {
        var cut = Render<SugarAlert>(parameters => parameters
            .Add(p => p.Title, "Success Notice")
            .Add(p => p.Color, SugarColor.Success)
        );

        Assert.Contains("bg-success/10", cut.Markup);
        Assert.Contains("Success Notice", cut.Markup);
    }

    [Fact]
    public void SugarSwitch_TogglesValue()
    {
        var isToggled = false;
        var cut = Render<SugarSwitch>(parameters => parameters
            .Add(p => p.Value, isToggled)
            .Add(p => p.ValueExpression, () => isToggled)
            .Add(p => p.ValueChanged, EventCallback.Factory.Create<bool>(this, val => isToggled = val))
        );

        var input = cut.Find("input[type='checkbox']");
        input.Change(true);

        Assert.True(isToggled);
    }

    [Fact]
    public void SugarCalendar_RendersMonthGridAndSelectsDate()
    {
        var testDate = new DateOnly(2026, 11, 19);
        var cut = Render<BlazorSugar.Components.DateTime.SugarCalendar>(parameters => parameters
            .Add(p => p.SelectedDate, testDate)
        );

        Assert.Contains("19", cut.Markup);
        Assert.Contains("Lu", cut.Markup);
        Assert.Contains("Do", cut.Markup);
    }

    [Fact]
    public void SugarDataGrid_RendersRowsAndHeader()
    {
        var testItems = new List<TestItem>
        {
            new("Blazor", "Active"),
            new("Tailwind", "Active")
        };

        var cut = Render<BlazorSugar.Components.Data.SugarDataGrid<TestItem>>(parameters => parameters
            .Add(p => p.Items, testItems)
            .Add(p => p.Columns, builder =>
            {
                builder.OpenComponent<BlazorSugar.Components.Data.SugarColumn<TestItem>>(0);
                builder.AddAttribute(1, "Title", "Name");
                builder.AddAttribute(2, "Property", (Func<TestItem, object>)(x => x.Name));
                builder.CloseComponent();
            })
        );

        Assert.Contains("Name", cut.Markup);
        Assert.Contains("Blazor", cut.Markup);
        Assert.Contains("Tailwind", cut.Markup);
    }

    public record TestItem(string Name, string Status);
}
