# Rendering performance

## Contenido
1. Evitar re-render de subárboles
2. Virtualización
3. Evitar miles de instancias de componentes
4. No recibir demasiados parámetros
5. CascadingValue con IsFixed
6. Evitar CaptureUnmatchedValues
7. SetParametersAsync manual
8. Eventos demasiado frecuentes
9. Evitar re-render tras eventos sin cambios de estado
10. Evitar recrear delegados en bucles

## 1. Evitar re-render de subárboles

Cuando ocurre un evento: se despacha al componente dueño del handler → se re-renderiza → pasa copias nuevas de los parámetros a cada hijo → cada hijo decide si re-renderiza (si `ShouldRender` devuelve `true`, que es el default, y los parámetros pueden haber cambiado). Esto baja recursivamente, así que un evento en un componente alto puede re-renderizar todo el árbol.

Dos formas de cortar la recursión:
- **Parámetros de tipos inmutables** (`string`, `int`, `bool`, `DateTime`): `<Customer CustomerId="item.CustomerId" />` no re-renderiza si el `int` no cambió.
- **Override de `ShouldRender` devolviendo `false`**: con parámetros no primitivos (modelos complejos, `RenderFragment`) cuyos valores no cambiaron, o en componentes solo visuales que no cambian después del primer render.

Solo preocúpate por subárboles caros que causan lag.

```razor
@code {
    private int prevInboundFlightId = 0;
    private int prevOutboundFlightId = 0;
    private bool shouldRender;

    [Parameter] public FlightInfo? InboundFlight { get; set; }
    [Parameter] public FlightInfo? OutboundFlight { get; set; }

    protected override void OnParametersSet()
    {
        shouldRender = InboundFlight?.FlightId != prevInboundFlightId
            || OutboundFlight?.FlightId != prevOutboundFlightId;

        prevInboundFlightId = InboundFlight?.FlightId ?? 0;
        prevOutboundFlightId = OutboundFlight?.FlightId ?? 0;
    }

    protected override bool ShouldRender() => shouldRender;
}
```

Un handler de evento también puede poner `shouldRender = true`, pero normalmente no hace falta decidirlo a ese nivel.

## 2. Virtualización

Para listas/grids con miles de entradas, usa el componente `Virtualize<TItem>`: simula el scroll de una lista enorme pero solo renderiza los elementos dentro del viewport (por ejemplo, 20 visibles de 100,000).

## 3. Evitar miles de instancias de componentes

Cada componente es una isla con su propio estado y ciclo de vida. Dividir la UI da granularidad de re-render, pero cada instancia cuesta memoria y CPU. Medición del equipo de ASP.NET Core en WASM: ~0.06 ms por instancia (componente simple con 3 parámetros); +2,000 instancias ≈ +0.12 s y la UI se siente lenta.

Dos enfoques:

**a) Inline del hijo en el padre** (se pierde el re-render independiente de cada hijo):

```razor
<div class="chat">
    @foreach (var message in messages)
    {
        <div class="chat-message">
            <span class="author">@message.Author</span>
            <span class="text">@message.Text</span>
        </div>
    }
</div>
```

**b) `RenderFragment` reutilizable en código**, sin overhead por componente:

```razor
@RenderWelcomeInfo
@RenderWelcomeInfo

@code {
    private RenderFragment RenderWelcomeInfo = @<p>Welcome to your new app!</p>;
}
```

Para reutilizarlo entre componentes, hazlo `public static`:

```razor
public static RenderFragment SayHello = @<h1>Hello!</h1>;
```

Con parámetros:

```razor
<div class="chat">
    @foreach (var message in messages)
    {
        @ChatMessageDisplay(message)
    }
</div>

@code {
    private RenderFragment<ChatMessage> ChatMessageDisplay = message =>
        @<div class="chat-message">
            <span class="author">@message.Author</span>
            <span class="text">@message.Text</span>
        </div>;
}
```

Limitaciones: no hay refresco independiente del subárbol ni se puede saltar su render cuando el padre renderiza (no hay frontera de componente). La asignación a un delegado `RenderFragment` solo funciona en archivos `.razor`. Para miembros no estáticos que un inicializador de campo no puede referenciar, usa una propiedad en lugar de un campo:

```csharp
protected RenderFragment DisplayTitle =>
    @<div>
        @TitleTemplate
    </div>;
```

## 4. No recibir demasiados parámetros

En un componente que se repite cientos o miles de veces, cada parámetro suma (~15 ms por parámetro en 4,000 celdas de `TableCell`; 10 parámetros ≈ 150 ms de lag). Agrupa en una clase:

```razor
@typeparam TItem

@code {
    [Parameter] public TItem? Data { get; set; }      // distinto por celda
    [Parameter] public GridOptions? Options { get; set; } // común a todas
}
```

Matiz: agrupar primitivos en una clase reduce el número de parámetros, pero cambia la detección de cambios: un parámetro no primitivo siempre dispara re-render, mientras que un primitivo solo si su valor cambió. Considera también eliminar el componente de celda e inlinear su lógica. Haz benchmark.

## 5. CascadingValue con IsFixed

- `IsFixed="false"` (default): cada receptor se suscribe a cambios; cada `[CascadingParameter]` es **sustancialmente más caro** que un `[Parameter]`.
- `IsFixed="true"`: los receptores toman el valor inicial sin suscripción; costo equivalente a un `[Parameter]`.

Úsalo siempre que el valor no cambie en el tiempo, incluido `this`:

```razor
<CascadingValue Value="this" IsFixed="true">
    <SomeOtherComponents />
</CascadingValue>
```

## 6. Evitar CaptureUnmatchedValues

```razor
<div @attributes="OtherAttributes">...</div>

@code {
    [Parameter(CaptureUnmatchedValues = true)]
    public IDictionary<string, object>? OtherAttributes { get; set; }
}
```

Es caro: el renderer empareja todos los parámetros contra los conocidos para construir el diccionario y rastrea cómo se sobrescriben atributos duplicados. Úsalo en componentes que no se repiten con frecuencia; evítalo en elementos de listas grandes o celdas de grids.

## 7. SetParametersAsync manual

La escritura de parámetros a propiedades `[Parameter]` usa reflexión. En casos extremos (cientos o miles de copias, muchos parámetros, impacto observable) se puede sobrescribir `SetParametersAsync` y asignar manualmente con un `switch` sobre `parameter.Name`, llamando al final a `base.SetParametersAsync(ParameterView.Empty)` para ejecutar el ciclo de vida sin reasignar.

```razor
public override Task SetParametersAsync(ParameterView parameters)
{
    foreach (var parameter in parameters)
    {
        switch (parameter.Name)
        {
            case nameof(MessageId): MessageId = (int)parameter.Value; break;
            case nameof(Text): Text = (string)parameter.Value; break;
            default: throw new ArgumentException($"Unknown parameter: {parameter.Name}");
        }
    }
    return base.SetParametersAsync(ParameterView.Empty);
}
```

No se recomienda en general: es laborioso y al apuntar a .NET 10 la mejora típica es <~10% incluso con 10,000+ instancias (la asignación por reflexión se ha optimizado). Haz benchmark primero; otros costos (p. ej. el transporte de diffs por SignalR en Interactive Server) suelen dominar.

## 8. Eventos demasiado frecuentes

`onmousemove` y `onscroll` pueden dispararse decenas o cientos de veces por segundo. Si no necesitas cada disparo, registra el listener en JS con throttle y notifica a .NET con menor frecuencia.

```razor
@implements IDisposable
@inject IJSRuntime JS

<h1>@message</h1>
<div @ref="mouseMoveElement" style="border:1px dashed red;height:200px;">Move mouse here</div>

@code {
    private ElementReference mouseMoveElement;
    private DotNetObjectReference<MyComponent>? selfReference;
    private string message = "Move the mouse in the box";

    [JSInvokable]
    public void HandleMouseMove(int x, int y)
    {
        message = $"Mouse move at {x}, {y}";
        StateHasChanged();
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            selfReference = DotNetObjectReference.Create(this);
            await JS.InvokeVoidAsync("onThrottledMouseMove",
                mouseMoveElement, selfReference, 500);
        }
    }

    public void Dispose() => selfReference?.Dispose();
}
```

```javascript
function onThrottledMouseMove(elem, component, interval) {
  elem.addEventListener('mousemove', _.throttle(e => {
    component.invokeMethodAsync('HandleMouseMove', e.offsetX, e.offsetY);
  }, interval));
}
```

(El ejemplo oficial usa `throttle` de Lodash; cualquier throttle propio sirve y evita la dependencia.)

## 9. Evitar re-render tras eventos sin cambios de estado

`ComponentBase` llama a `StateHasChanged` automáticamente tras cada handler. Si el handler no cambia estado, usa `IHandleEvent`.

**Todo el componente** (ningún handler dispara re-render):

```razor
@implements IHandleEvent

@code {
    Task IHandleEvent.HandleEventAsync(
        EventCallbackWorkItem callback, object? arg) => callback.InvokeAsync(arg);
}
```

**Un handler concreto**, con la utilidad `EventUtil`:

```csharp
public static class EventUtil
{
    public static Action AsNonRenderingEventHandler(Action callback)
        => new SyncReceiver(callback).Invoke;
    public static Action<TValue> AsNonRenderingEventHandler<TValue>(Action<TValue> callback)
        => new SyncReceiver<TValue>(callback).Invoke;
    public static Func<Task> AsNonRenderingEventHandler(Func<Task> callback)
        => new AsyncReceiver(callback).Invoke;
    public static Func<TValue, Task> AsNonRenderingEventHandler<TValue>(Func<TValue, Task> callback)
        => new AsyncReceiver<TValue>(callback).Invoke;

    private record SyncReceiver(Action callback) : ReceiverBase { public void Invoke() => callback(); }
    private record SyncReceiver<T>(Action<T> callback) : ReceiverBase { public void Invoke(T arg) => callback(arg); }
    private record AsyncReceiver(Func<Task> callback) : ReceiverBase { public Task Invoke() => callback(); }
    private record AsyncReceiver<T>(Func<T, Task> callback) : ReceiverBase { public Task Invoke(T arg) => callback(arg); }

    private record ReceiverBase : IHandleEvent
    {
        public Task HandleEventAsync(EventCallbackWorkItem item, object arg) => item.InvokeAsync(arg);
    }
}
```

Uso: `<button @onclick="EventUtil.AsNonRenderingEventHandler(HandleClick2)">` o con argumentos: `EventUtil.AsNonRenderingEventHandler<MouseEventArgs>(HandleClick3)`.

**Advertencia:** este enfoque no propaga excepciones a los `ErrorBoundary` (ver dotnet/aspnetcore #54543; la solución pasa por `ComponentBase.DispatchExceptionAsync`). Úsalo solo donde realmente evite renders costosos.

## 10. Evitar recrear delegados en bucles

`@onclick="@(e => UpdateHeading(e, buttonNumber))"` dentro de un `@for` recrea un delegado por elemento en cada render. Con pocos botones no importa; con muchos, degrada. Precrea los delegados una sola vez y usa `@key`:

```razor
@foreach (var button in Buttons)
{
    <p>
        <button @key="button.Id" @onclick="button.Action">Button #@button.Id</button>
    </p>
}

@code {
    private List<Button> Buttons { get; set; } = new();

    protected override void OnInitialized()
    {
        for (var i = 0; i < 100; i++)
        {
            var button = new Button { Id = Guid.NewGuid().ToString() };
            button.Action = e => UpdateHeading(button, e);
            Buttons.Add(button);
        }
    }

    private class Button
    {
        public string? Id { get; set; }
        public Action<MouseEventArgs> Action { get; set; } = e => { };
    }
}
```
