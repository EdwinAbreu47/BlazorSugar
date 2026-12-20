using Bunit;
using BlazorSugar.Components.Forms;
using Microsoft.AspNetCore.Components;
using Xunit;

namespace BlazorSugar.Tests;

public class FormsTests : BunitContext
{
    [Fact]
    public void SugarInput_RendersLabelAndPlaceholder()
    {
        var value = "";
        var cut = Render<SugarInput>(parameters => parameters
            .Add(p => p.Label, "Email")
            .Add(p => p.Placeholder, "user@example.com")
            .Add(p => p.Value, value)
            .Add(p => p.ValueExpression, () => value)
            .Add(p => p.ValueChanged, EventCallback.Factory.Create<string>(this, v => value = v ?? ""))
        );

        Assert.Contains("Email", cut.Markup);
        var input = cut.Find("input");
        Assert.Equal("user@example.com", input.GetAttribute("placeholder"));
    }

    [Fact]
    public void SugarInput_DisabledSetsAttribute()
    {
        var value = "locked";
        var cut = Render<SugarInput>(parameters => parameters
            .Add(p => p.Disabled, true)
            .Add(p => p.Value, value)
            .Add(p => p.ValueExpression, () => value)
            .Add(p => p.ValueChanged, EventCallback.Factory.Create<string>(this, v => value = v ?? ""))
        );

        var input = cut.Find("input");
        Assert.True(input.HasAttribute("disabled"));
    }

    [Fact]
    public void SugarTextArea_RendersLabelAndValue()
    {
        var text = "Initial bio";
        var cut = Render<SugarTextArea>(parameters => parameters
            .Add(p => p.Label, "Bio")
            .Add(p => p.Value, text)
            .Add(p => p.ValueExpression, () => text)
            .Add(p => p.ValueChanged, EventCallback.Factory.Create<string>(this, v => text = v ?? ""))
        );

        Assert.Contains("Bio", cut.Markup);
        var textarea = cut.Find("textarea");
        Assert.Equal("Initial bio", textarea.GetAttribute("value") ?? textarea.TextContent);
    }

    [Fact]
    public void SugarCheckbox_TogglesValue()
    {
        var isChecked = false;
        var cut = Render<SugarCheckbox>(parameters => parameters
            .Add(p => p.Label, "Accept terms")
            .Add(p => p.Value, isChecked)
            .Add(p => p.ValueExpression, () => isChecked)
            .Add(p => p.ValueChanged, EventCallback.Factory.Create<bool>(this, v => isChecked = v))
        );

        Assert.Contains("Accept terms", cut.Markup);
        cut.Find("input[type='checkbox']").Change(true);
        Assert.True(isChecked);
    }

    [Fact]
    public void SugarNumberStepper_IncrementsAndRespectsMax()
    {
        var count = 9;
        var cut = Render<SugarNumberStepper>(parameters => parameters
            .Add(p => p.Label, "Quantity")
            .Add(p => p.Value, count)
            .Add(p => p.Min, 0)
            .Add(p => p.Max, 10)
            .Add(p => p.Step, 1)
            .Add(p => p.ValueChanged, EventCallback.Factory.Create<int>(this, v => count = v))
        );

        var buttons = cut.FindAll("button");
        Assert.Equal(2, buttons.Count);

        // Click increment (+) button
        buttons[1].Click();
        Assert.Equal(10, count);
    }

    [Fact]
    public void SugarPasswordInput_RendersPasswordTypeByDefault()
    {
        var pwd = "";
        var cut = Render<SugarPasswordInput>(parameters => parameters
            .Add(p => p.Label, "Password")
            .Add(p => p.Value, pwd)
            .Add(p => p.ValueExpression, () => pwd)
            .Add(p => p.ValueChanged, EventCallback.Factory.Create<string>(this, v => pwd = v ?? ""))
        );

        var input = cut.Find("input");
        Assert.Equal("password", input.GetAttribute("type"));
    }

    [Fact]
    public void SugarSearchBar_RendersPlaceholder()
    {
        var query = "";
        var cut = Render<SugarSearchBar>(parameters => parameters
            .Add(p => p.Placeholder, "Search components...")
            .Add(p => p.Value, query)
            .Add(p => p.ValueExpression, () => query)
            .Add(p => p.ValueChanged, EventCallback.Factory.Create<string>(this, v => query = v))
        );

        var input = cut.Find("input");
        Assert.Equal("Search components...", input.GetAttribute("placeholder"));
    }
}
