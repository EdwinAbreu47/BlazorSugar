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

    [Fact]
    public void SugarTrendChip_RendersPositiveIndicator()
    {
        var cut = Render<SugarTrendChip>(parameters => parameters
            .Add(p => p.Value, 14.2)
        );

        Assert.Contains("+14.2%", cut.Markup);
        Assert.Contains("bg-emerald-500", cut.Markup);
    }

    [Fact]
    public void SugarRating_UpdatesValueOnStarClick()
    {
        var rating = 2.0;
        var cut = Render<SugarRating>(parameters => parameters
            .Add(p => p.Value, rating)
            .Add(p => p.ValueChanged, EventCallback.Factory.Create<double>(this, val => rating = val))
        );

        var buttons = cut.FindAll("button");
        Assert.Equal(5, buttons.Count);

        buttons[3].Click(); // 4th star -> rating = 4
        Assert.Equal(4.0, rating);
    }

    [Fact]
    public void SugarKpi_RendersTitleValueAndTrend()
    {
        var cut = Render<BlazorSugar.Components.Data.SugarKpi>(parameters => parameters
            .Add(p => p.Title, "Total Revenue")
            .Add(p => p.Value, 28441)
            .Add(p => p.Prefix, "$")
            .Add(p => p.Trend, 12.5)
            .Add(p => p.SparklineData, new double[] { 10, 20, 30, 40 })
        );

        Assert.Contains("Total Revenue", cut.Markup);
        Assert.Contains("$28,441", cut.Markup);
        Assert.Contains("+12.5%", cut.Markup);
        Assert.NotNull(cut.Find("svg"));
    }

    [Fact]
    public void SugarBarChart_RendersSvgBars()
    {
        var data = new List<BlazorSugar.Components.Charts.ChartDataPoint>
        {
            new("Lun", 100),
            new("Mar", 200)
        };

        var cut = Render<BlazorSugar.Components.Charts.SugarBarChart>(parameters => parameters
            .Add(p => p.Title, "Ventas Semanales")
            .Add(p => p.DataPoints, data)
        );

        Assert.Contains("Ventas Semanales", cut.Markup);
        Assert.Contains("Lun", cut.Markup);
        Assert.Contains("Mar", cut.Markup);
        Assert.Equal(2, cut.FindAll("rect").Count);
    }

    [Fact]
    public void SugarAccordion_TogglesItemContentWithSmoothGridTransition()
    {
        var cut = Render<SugarAccordion>(parameters => parameters
            .AddChildContent(builder =>
            {
                builder.OpenComponent<SugarAccordionItem>(0);
                builder.AddAttribute(1, "Title", "Item 1");
                builder.AddAttribute(2, "InitiallyOpen", false);
                builder.AddAttribute(3, "ChildContent", (RenderFragment)(b => b.AddContent(0, "Contenido Detallado")));
                builder.CloseComponent();
            })
        );

        Assert.Contains("Item 1", cut.Markup);
        Assert.Contains("grid-rows-[0fr]", cut.Markup);
        Assert.Contains("aria-expanded=\"false\"", cut.Markup);

        cut.Find("button").Click();
        Assert.Contains("grid-rows-[1fr]", cut.Markup);
        Assert.Contains("aria-expanded=\"true\"", cut.Markup);
        Assert.Contains("Contenido Detallado", cut.Markup);
    }

    [Fact]
    public void SugarTabs_RendersTitleAndLabelAndSwitchesTab()
    {
        var cut = Render<BlazorSugar.Components.Collections.SugarTabs>(parameters => parameters
            .Add(p => p.Variant, "solid")
            .AddChildContent(builder =>
            {
                builder.OpenComponent<BlazorSugar.Components.Collections.SugarTab>(0);
                builder.AddAttribute(1, "Key", "t1");
                builder.AddAttribute(2, "Label", "Visión General");
                builder.AddAttribute(3, "Badge", "Nuevo");
                builder.AddAttribute(4, "ChildContent", (RenderFragment)(b => b.AddContent(0, "Panel 1")));
                builder.CloseComponent();

                builder.OpenComponent<BlazorSugar.Components.Collections.SugarTab>(5);
                builder.AddAttribute(6, "Key", "t2");
                builder.AddAttribute(7, "Title", "Analítica");
                builder.AddAttribute(8, "ChildContent", (RenderFragment)(b => b.AddContent(0, "Panel 2")));
                builder.CloseComponent();
            })
        );

        Assert.Contains("Visión General", cut.Markup);
        Assert.Contains("Nuevo", cut.Markup);
        Assert.Contains("Analítica", cut.Markup);
        Assert.Contains("Panel 1", cut.Markup);

        var tabButtons = cut.FindAll("button[role='tab']");
        Assert.Equal(2, tabButtons.Count);
        tabButtons[1].Click();

        Assert.Contains("Panel 2", cut.Markup);
    }

    [Fact]
    public void SugarTable_RendersComposableStructure()
    {
        var cut = Render<BlazorSugar.Components.Data.SugarTable>(parameters => parameters
            .Add(p => p.Striped, true)
            .AddChildContent(builder =>
            {
                builder.OpenComponent<BlazorSugar.Components.Data.SugarTableHeader>(0);
                builder.AddAttribute(1, "ChildContent", (RenderFragment)(hb =>
                {
                    hb.OpenComponent<BlazorSugar.Components.Data.SugarTableColumn>(0);
                    hb.AddAttribute(1, "Title", "Usuario");
                    hb.CloseComponent();
                }));
                builder.CloseComponent();

                builder.OpenComponent<BlazorSugar.Components.Data.SugarTableBody>(2);
                builder.AddAttribute(3, "ChildContent", (RenderFragment)(bb =>
                {
                    bb.OpenComponent<BlazorSugar.Components.Data.SugarTableRow>(0);
                    bb.AddAttribute(1, "ChildContent", (RenderFragment)(rb =>
                    {
                        rb.OpenComponent<BlazorSugar.Components.Data.SugarTableCell>(0);
                        rb.AddAttribute(1, "ChildContent", (RenderFragment)(cb => cb.AddContent(0, "Kate Moore")));
                        rb.CloseComponent();
                    }));
                    bb.CloseComponent();
                }));
                builder.CloseComponent();
            })
        );

        Assert.Contains("Usuario", cut.Markup);
        Assert.Contains("Kate Moore", cut.Markup);
    }

    [Fact]
    public void SugarSidebar_TogglesCollapseAndSelectsItem()
    {
        var cut = Render<BlazorSugar.Components.Navigation.SugarSidebar>(parameters => parameters
            .Add(p => p.Collapsed, false)
            .Add(p => p.ActiveKey, "dash")
            .AddChildContent(builder =>
            {
                builder.OpenComponent<BlazorSugar.Components.Navigation.SugarSidebarItem>(0);
                builder.AddAttribute(1, "Key", "dash");
                builder.AddAttribute(2, "Title", "Panel General");
                builder.AddAttribute(3, "Badge", "Live");
                builder.CloseComponent();
            })
        );

        Assert.Contains("Panel General", cut.Markup);
        Assert.Contains("Live", cut.Markup);
        Assert.Contains("w-64", cut.Markup);
    }

    [Fact]
    public void SugarNavbar_RendersBrandAndNavigationItems()
    {
        var cut = Render<BlazorSugar.Components.Navigation.SugarNavbar>(parameters => parameters
            .Add(p => p.Variant, "floating")
            .Add(p => p.ActiveKey, "features")
            .AddChildContent(builder =>
            {
                builder.OpenComponent<BlazorSugar.Components.Navigation.SugarNavbarItem>(0);
                builder.AddAttribute(1, "Key", "features");
                builder.AddAttribute(2, "Title", "Características");
                builder.CloseComponent();
            })
        );

        Assert.Contains("Características", cut.Markup);
    }

    [Fact]
    public void SugarCarousel_NavigatesSlides()
    {
        var slides = new List<BlazorSugar.Components.Data.SugarCarousel.CarouselSlide>
        {
            new("Slide Uno", "Descripción Uno", "B1"),
            new("Slide Dos", "Descripción Dos", "B2")
        };

        var cut = Render<BlazorSugar.Components.Data.SugarCarousel>(parameters => parameters
            .Add(p => p.Slides, slides)
            .Add(p => p.ShowThumbnails, true)
        );

        Assert.Contains("Slide Uno", cut.Markup);
        cut.Find("button[aria-label='Siguiente']").Click();
        Assert.Contains("Slide Dos", cut.Markup);
    }

    [Fact]
    public void SugarAgenda_RendersDaysAndEvents()
    {
        var days = new List<BlazorSugar.Components.Data.SugarAgenda.AgendaDay>
        {
            new("jue", "Jue", "19")
        };
        var items = new List<BlazorSugar.Components.Data.SugarAgenda.AgendaItem>
        {
            new() { DayKey = "jue", StartTime = "09:30 AM", Title = "Demo BlazorSugar", Category = "Release" }
        };

        var cut = Render<BlazorSugar.Components.Data.SugarAgenda>(parameters => parameters
            .Add(p => p.Days, days)
            .Add(p => p.Items, items)
            .Add(p => p.SelectedDayKey, "jue")
        );

        Assert.Contains("Demo BlazorSugar", cut.Markup);
        Assert.Contains("09:30 AM", cut.Markup);
        Assert.Contains("Release", cut.Markup);
    }

    [Fact]
    public void SugarMap_RendersMarkersAndTelemetryHud()
    {
        var markers = new List<BlazorSugar.Components.Data.SugarMap.MapMarker>
        {
            new() { Id = "sdq", Name = "Santo Domingo", Coordinates = "18.48° N, 69.93° W", Metric = "8 ms" }
        };

        var cut = Render<BlazorSugar.Components.Data.SugarMap>(parameters => parameters
            .Add(p => p.Title, "Mapa Global")
            .Add(p => p.Markers, markers)
        );

        Assert.Contains("Mapa Global", cut.Markup);
        Assert.Contains("Santo Domingo", cut.Markup);
        Assert.Contains("8 ms", cut.Markup);
    }

    [Fact]
    public void SugarKanban_MovesCardWithDragAndDrop()
    {
        var cols = new List<BlazorSugar.Components.Data.SugarKanban.KanbanColumn>
        {
            new("todo", "Por Hacer"),
            new("done", "Completado")
        };
        var card = new BlazorSugar.Components.Data.SugarKanban.KanbanCard
        {
            Id = "c1",
            Code = "SUG-01",
            Title = "Tarea Arrastrable",
            ColumnKey = "todo"
        };
        var cards = new List<BlazorSugar.Components.Data.SugarKanban.KanbanCard> { card };
        BlazorSugar.Components.Data.SugarKanban.KanbanCard? movedCard = null;

        var cut = Render<BlazorSugar.Components.Data.SugarKanban>(parameters => parameters
            .Add(p => p.Columns, cols)
            .Add(p => p.Cards, cards)
            .Add(p => p.OnCardMoved, EventCallback.Factory.Create<BlazorSugar.Components.Data.SugarKanban.KanbanCard>(this, c => movedCard = c))
        );

        var draggableEl = cut.Find("[draggable='true']");
        draggableEl.TriggerEvent("ondragstart", new Microsoft.AspNetCore.Components.Web.DragEventArgs());

        var columnEls = cut.FindAll("[ondragover]");
        // Trigger drop on the second column ("done")
        columnEls.Last().TriggerEvent("ondrop", new Microsoft.AspNetCore.Components.Web.DragEventArgs());

        Assert.Equal("done", card.ColumnKey);
        Assert.NotNull(movedCard);
    }

    [Fact]
    public void SugarDrawer_RendersOpenWithPlacementAndFooter()
    {
        var isOpen = true;
        var cut = Render<BlazorSugar.Components.Overlays.SugarDrawer>(parameters => parameters
            .Add(p => p.IsOpen, isOpen)
            .Add(p => p.IsOpenChanged, EventCallback.Factory.Create<bool>(this, v => isOpen = v))
            .Add(p => p.Title, "Panel Lateral")
            .Add(p => p.Placement, "left")
            .Add(p => p.Width, "420px")
            .AddChildContent("<p>Contenido del Drawer</p>")
            .Add(p => p.FooterContent, (RenderFragment)(b => b.AddContent(0, "Botón Guardar")))
        );

        Assert.Contains("Panel Lateral", cut.Markup);
        Assert.Contains("Contenido del Drawer", cut.Markup);
        Assert.Contains("Botón Guardar", cut.Markup);

        cut.Find("button[aria-label='Cerrar panel']").Click();
        Assert.False(isOpen);
    }

    [Fact]
    public void SugarCommand_RendersItemsAndFiresOnItemSelected()
    {
        var isOpen = true;
        BlazorSugar.Components.Navigation.SugarCommandItem? selected = null;
        var items = new List<BlazorSugar.Components.Navigation.SugarCommandItem>
        {
            new("cmd-1", "Alternar Tema", "Acciones", "⌘T")
        };

        var cut = Render<BlazorSugar.Components.Navigation.SugarCommand>(parameters => parameters
            .Add(p => p.IsOpen, isOpen)
            .Add(p => p.IsOpenChanged, EventCallback.Factory.Create<bool>(this, v => isOpen = v))
            .Add(p => p.Items, items)
            .Add(p => p.OnItemSelected, EventCallback.Factory.Create<BlazorSugar.Components.Navigation.SugarCommandItem>(this, item => selected = item))
        );

        Assert.Contains("Alternar Tema", cut.Markup);
        Assert.Contains("Acciones", cut.Markup);
        Assert.Contains("⌘T", cut.Markup);

        var cmdButtons = cut.FindAll("button");
        // Second button is the command item (first is ESC button)
        cmdButtons[1].Click();

        Assert.NotNull(selected);
        Assert.Equal("cmd-1", selected!.Id);
        Assert.False(isOpen);
    }

    [Fact]
    public void SugarModal_RendersOpenWithAnimationAndCloses()
    {
        var isOpen = true;

        var cut = Render<BlazorSugar.Components.Overlays.SugarModal>(parameters => parameters
            .Add(p => p.IsOpen, isOpen)
            .Add(p => p.IsOpenChanged, EventCallback.Factory.Create<bool>(this, v => isOpen = v))
            .Add(p => p.Title, "Modal de Confirmación")
            .AddChildContent("<p>Cuerpo del diálogo</p>")
        );

        Assert.Contains("Modal de Confirmación", cut.Markup);
        Assert.Contains("Cuerpo del diálogo", cut.Markup);
        Assert.Contains("sugar-modal-enter", cut.Markup);
        Assert.Contains("sugar-backdrop-enter", cut.Markup);

        cut.Find("button[aria-label='Cerrar modal']").Click();
        Assert.False(isOpen);
    }

    [Fact]
    public void SugarBadge_RendersPingAnimationAndPlacement()
    {
        var cut = Render<SugarBadge>(parameters => parameters
            .Add(p => p.Text, "99+")
            .Add(p => p.Placement, "bottom-left")
            .Add(p => p.Animation, SugarBadgeAnimation.Ping)
            .Add(p => p.Color, SugarColor.Accent)
            .AddChildContent("<button>Buzón</button>")
        );

        Assert.Contains("99+", cut.Markup);
        Assert.Contains("bottom-0 left-0", cut.Markup);
        Assert.Contains("animate-ping", cut.Markup);
        Assert.Contains("bg-accent", cut.Markup);
    }

    [Fact]
    public void SugarAlert_SupportsClosableAndAnimation()
    {
        var isOpen = true;
        var cut = Render<SugarAlert>(parameters => parameters
            .Add(p => p.Title, "Alerta Animada")
            .Add(p => p.Closable, true)
            .Add(p => p.IsOpen, isOpen)
            .Add(p => p.IsOpenChanged, EventCallback.Factory.Create<bool>(this, v => isOpen = v))
        );

        Assert.Contains("Alerta Animada", cut.Markup);
        Assert.Contains("sugar-alert-enter", cut.Markup);

        cut.Find("button[aria-label='Cerrar alerta']").Click();
        Assert.False(isOpen);
    }

    [Fact]
    public void SugarToastService_TracksToastsAndFiresEvents()
    {
        var service = new BlazorSugar.Services.SugarToastService();
        var changeFired = false;
        service.OnToastsChanged += () => changeFired = true;

        var id = service.Success("Operación Exitosa", "Detalle de prueba", SugarPlacement.TopLeft, 0);

        Assert.True(changeFired);
        Assert.Single(service.ActiveToasts);
        Assert.Equal("Operación Exitosa", service.ActiveToasts[0].Title);
        Assert.Equal(SugarPlacement.TopLeft, service.ActiveToasts[0].Placement);
        Assert.Equal(SugarColor.Success, service.ActiveToasts[0].Color);

        service.ClearAll();
        Assert.Empty(service.ActiveToasts);
    }

    [Fact]
    public void SugarPopover_RendersOpenWithArrowAndPlacement()
    {
        var isOpen = true;
        var cut = Render<BlazorSugar.Components.Overlays.SugarPopover>(parameters => parameters
            .Add(p => p.IsOpen, isOpen)
            .Add(p => p.Placement, "top")
            .Add(p => p.Title, "Detalles Rápidos")
            .Add(p => p.ShowArrow, true)
            .Add(p => p.ChildContent, (RenderFragment)(b => b.AddContent(0, "Cuerpo del Popover")))
        );

        Assert.Contains("Detalles Rápidos", cut.Markup);
        Assert.Contains("Cuerpo del Popover", cut.Markup);
        Assert.Contains("bottom-full", cut.Markup); // top placement
    }

    [Fact]
    public void SugarRadioGroup_SelectsValueAndRendersDot()
    {
        var selected = "dev";
        var cut = Render<SugarRadioGroup<string>>(parameters => parameters
            .Add(p => p.Value, selected)
            .Add(p => p.ValueChanged, EventCallback.Factory.Create<string>(this, v => selected = v))
            .Add(p => p.ChildContent, (RenderFragment)(b =>
            {
                b.OpenComponent<SugarRadio<string>>(0);
                b.AddAttribute(1, "Value", "dev");
                b.AddAttribute(2, "Label", "Desarrollo");
                b.CloseComponent();

                b.OpenComponent<SugarRadio<string>>(3);
                b.AddAttribute(4, "Value", "prod");
                b.AddAttribute(5, "Label", "Producción");
                b.CloseComponent();
            }))
        );

        Assert.Contains("Desarrollo", cut.Markup);
        Assert.Contains("Producción", cut.Markup);
        Assert.Contains("scale-100", cut.Markup); // checked indicator
    }

    [Fact]
    public void SugarCheckbox_RendersIndeterminateAndCardMode()
    {
        var isChecked = false;
        var cut = Render<SugarCheckbox>(parameters => parameters
            .Add(p => p.Value, isChecked)
            .Add(p => p.ValueExpression, () => isChecked)
            .Add(p => p.ValueChanged, EventCallback.Factory.Create<bool>(this, v => isChecked = v))
            .Add(p => p.IsIndeterminate, true)
            .Add(p => p.IsCard, true)
            .Add(p => p.Label, "Selección Parcial")
        );

        Assert.Contains("Selección Parcial", cut.Markup);
        Assert.Contains("rounded-2xl", cut.Markup); // Card mode
        // Indeterminate renders a horizontal line svg
        Assert.Contains("d=\"M20 12H4\"", cut.Markup);
    }

    [Fact]
    public void SugarPasswordInput_TogglesVisibilityAndCalculatesStrength()
    {
        var password = "SugarSecure!2026";
        var cut = Render<SugarPasswordInput>(parameters => parameters
            .Add(p => p.Value, password)
            .Add(p => p.ValueExpression, () => password)
            .Add(p => p.ShowStrengthMeter, true)
            .Add(p => p.ShowToggleVisibility, true)
            .Add(p => p.Label, "Contraseña Maestra")
        );

        Assert.Contains("Contraseña Maestra", cut.Markup);
        var input = cut.Find("input");
        Assert.Equal("password", input.GetAttribute("type"));

        // Toggle visibility button
        var toggleBtn = cut.Find("button[aria-label='Ver contraseña']");
        toggleBtn.Click();

        input = cut.Find("input");
        Assert.Equal("text", input.GetAttribute("type"));

        // Strength meter check (length >= 12, upper, lower, digits, symbols = score 4 = Excelente)
        Assert.Contains("Excelente", cut.Markup);

        // Click clear button
        var clearBtn = cut.Find("button[aria-label='Limpiar contraseña']");
        clearBtn.Click();

        input = cut.Find("input");
        Assert.Equal(string.Empty, input.GetAttribute("value"));
    }

    [Fact]
    public void SugarSearchBar_RendersShortcutAndClearsText()
    {
        var query = "blazor";
        var cleared = false;
        var searchReceived = "";

        var cut = Render<SugarSearchBar>(parameters => parameters
            .Add(p => p.Value, query)
            .Add(p => p.ValueExpression, () => query)
            .Add(p => p.ShortcutText, "⌘K")
            .Add(p => p.ShowClearButton, true)
            .Add(p => p.OnClear, () => { cleared = true; })
            .Add(p => p.OnSearch, EventCallback.Factory.Create<string>(this, q => searchReceived = q))
        );

        Assert.Contains("⌘K", cut.Markup);
        var input = cut.Find("input");
        Assert.Equal("blazor", input.GetAttribute("value"));

        // Click clear button
        var clearBtn = cut.Find("button[aria-label='Limpiar búsqueda']");
        clearBtn.Click();

        Assert.True(cleared);
        Assert.Equal(string.Empty, searchReceived);
    }

    public record TestItem(string Name, string Status);
}
