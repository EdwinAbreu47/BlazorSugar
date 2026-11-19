# JS interop, métricas, tracing y profiling

## Contenido
1. Rendimiento de JS interop
2. Métricas y tracing (.NET 10+)
3. Profiling en el navegador (WASM)

## 1. Rendimiento de JS interop

Cada llamada .NET ↔ JS tiene overhead: es asíncrona y los parámetros/retornos se serializan a JSON. En Blazor Server además viaja por la red.

### Evitar llamadas excesivamente granulares
Mal (una llamada por elemento):

```csharp
foreach (var item in items)
    await JS.InvokeVoidAsync("localStorage.setItem", item.Id, JsonSerializer.Serialize(item));
```

Bien (una sola llamada):

```csharp
await JS.InvokeVoidAsync("storeAllInLocalStorage", items);
```

```javascript
function storeAllInLocalStorage(items) {
  items.forEach(item => localStorage.setItem(item.id, JSON.stringify(item)));
}
```

En WASM, agrupar solo mejora de forma notable si el componente hace muchísimas llamadas.

### Llamadas síncronas (solo componentes de cliente)
Las llamadas son asíncronas para que los componentes sean compatibles con todos los render modes (en servidor tienen que serlo). Si el componente **solo** corre en WASM, las síncronas tienen menos overhead y evitan estados intermedios mientras se espera el resultado (menos ciclos de render).

.NET → JS: castear `IJSRuntime` a `IJSInProcessRuntime`:

```razor
@inject IJSRuntime JS

@code {
    void HandleSomeEvent()
    {
        var jsInProcess = (IJSInProcessRuntime)JS;
        var value = jsInProcess.Invoke<string>("javascriptFunctionIdentifier");
    }
}
```

Con módulos: `IJSInProcessObjectReference`. Implementa `IAsyncDisposable`/`IDisposable` y **debe liberarse** para evitar fugas de memoria:

```razor
@inject IJSRuntime JS
@implements IAsyncDisposable

@code {
    private IJSInProcessObjectReference? module;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            var jsInProcess = (IJSInProcessRuntime)JS;
            module = await jsInProcess.Invoke<IJSInProcessObjectReference>("import", "./scripts.js");
            var value = module.Invoke<string>("javascriptFunctionIdentifier");
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (module is not null)
            await module.DisposeAsync();
    }
}
```

(El ejemplo oficial usa `void IDisposable.Dispose()` con `await` dentro, que no compila; usa `IAsyncDisposable` como arriba.) En WASM no hay circuito, así que no hace falta capturar `JSDisconnectedException`.

JS → .NET: usa `DotNet.invokeMethod` en lugar de `DotNet.invokeMethodAsync`. Funciona si el componente solo se renderiza en WASM y el método llamado devuelve de forma síncrona (no `Task`/`Promise`).

### [JSImport]/[JSExport] (WASM, .NET 7+)
Ofrece mejor rendimiento y estabilidad que la API de JS interop anterior a .NET 7. Ver "JavaScript JSImport/JSExport interop with ASP.NET Core Blazor". Es la opción preferida para interop intensivo en WASM.

## 2. Métricas y tracing (.NET 10+)

Sirven para monitorear y diagnosticar rendimiento, interacciones y comportamiento de componentes en producción.

### Configuración (OpenTelemetry, en `Program`)

```csharp
builder.Services.ConfigureOpenTelemetryMeterProvider(meterProvider =>
{
    meterProvider.AddMeter("Microsoft.AspNetCore.Components");
    meterProvider.AddMeter("Microsoft.AspNetCore.Components.Lifecycle");
    meterProvider.AddMeter("Microsoft.AspNetCore.Components.Server.Circuits");
});

builder.Services.ConfigureOpenTelemetryTracerProvider(tracerProvider =>
{
    tracerProvider.AddSource("Microsoft.AspNetCore.Components");
    tracerProvider.AddSource("Microsoft.AspNetCore.Components.Server.Circuits");
});
```

### Meters
`Microsoft.AspNetCore.Components`:
- `aspnetcore.components.navigate`: total de cambios de ruta.
- `aspnetcore.components.handle_event.duration`: duración del procesamiento de eventos del navegador, incluida la lógica de negocio.

`Microsoft.AspNetCore.Components.Lifecycle`:
- `aspnetcore.components.update_parameters.duration`: duración del procesamiento de parámetros.
- `aspnetcore.components.render_diff.duration`: duración de los lotes de render.
- `aspnetcore.components.render_diff.size`: tamaño de los lotes de render.

`Microsoft.AspNetCore.Components.Server.Circuits` (solo Blazor Server):
- `aspnetcore.components.circuit.active`, `.connected`, `.duration`.

### Tracing
Tres tipos de actividades (fuentes `Microsoft.AspNetCore.Components` y `...Server.Circuits`):
- **Ciclo de vida del circuito**: `...Circuits.StartCircuit` (`Circuit {circuitId}`), tag `aspnetcore.components.circuit.id`.
- **Navegación**: `Microsoft.AspNetCore.Components.Navigate` (`Route {route} -> {componentType}`), tags `aspnetcore.components.route`, `aspnetcore.components.type`.
- **Manejo de eventos**: `Microsoft.AspNetCore.Components.HandleEvent` (`Event {attributeName} -> {componentType}.{methodName}`), tags `aspnetcore.components.attribute.name`, `code.function.name`, `aspnetcore.components.type`.

Útil para saber qué componente y página causó una excepción, y en qué circuito/contexto HTTP.

## 3. Profiling en el navegador (WASM)

Requisito: `dotnet workload install wasm-tools`.

Propiedades MSBuild para integrar el profiler con las DevTools:

| Propiedad | Valor | Descripción |
|---|---|---|
| `WasmProfilers` | `browser` | Profilers Mono (`browser`, `log`; separar con `;`) |
| `WasmNativeStrip` | `false` | No recortar el ejecutable nativo |
| `WasmNativeDebugSymbols` | `true` | Símbolos de debug nativos |

Habilitar profilers aumenta tamaño y empeora rendimiento: **no publiques a producción con profilers activos.** Condiciona el bloque a un símbolo propio:

```xml
<PropertyGroup Condition="'$(BlazorSampleProfilingEnabled)' == 'true'">
  <WasmProfilers>browser;</WasmProfilers>
  <WasmNativeStrip>false</WasmNativeStrip>
  <WasmNativeDebugSymbols>true</WasmNativeDebugSymbols>
  <WasmDebugLevel>0</WasmDebugLevel> <!-- desactiva el debugger -->
</PropertyGroup>
```

Se activa con `/p:BlazorSampleProfilingEnabled=true` en `dotnet build`/`publish`. Alternativa por CLI: `/p:WasmProfilers=browser /p:WasmNativeStrip=false /p:WasmNativeDebugSymbols=true`.

Notas:
- `WasmProfilers` no requiere AOT; el profiler de DevTools también funciona con AOT (`RunAOTCompilation`/`RunAOTCompilationAfterBuild` en `true`) y sin `WasmProfilers`.
- Para ver nombres de métodos AOT en DevTools, instala la extensión *C/C++ DevTools Support (DWARF)* de Chrome.
- El header HTTP `Timing-Allow-Origin` permite mediciones de tiempo más precisas.

### Intervalo de muestreo (default 10 ms)
```xml
<WasmProfilers>browser:interval=50;</WasmProfilers>
```

### Filtrado con callspec
```xml
<WasmProfilers>browser:callspec=N:SampleApp,interval=50</WasmProfilers>
```

Filtros: `all` (todos los assemblies), `program` (assembly de entrada), `{ASSEMBLY}`, `M:Type:{METHOD}`, `N:{NAMESPACE}`, `T:{TYPE}`, `+EXPR` (incluir), `-EXPR` (excluir).
