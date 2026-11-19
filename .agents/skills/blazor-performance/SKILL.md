---
name: blazor-performance
description: Mejores prácticas de rendimiento para Blazor (ASP.NET Core .NET 8/9/10), con énfasis en Blazor WebAssembly. Úsalo siempre que se escriba, revise o depure código Blazor/Razor donde importe la velocidad, el consumo de memoria o el tamaño de descarga. Aplícalo cuando el usuario mencione lag, UI lenta, listas o grids grandes, re-renders, ShouldRender, StateHasChanged, Virtualize, CascadingValue/IsFixed, CaptureUnmatchedValues, SetParametersAsync, eventos frecuentes (onmousemove, onscroll), JS interop, JSImport/JSExport, AOT, trimming, dotnet.wasm, tamaño del bundle, InvariantGlobalization, compresión Brotli, lazy loading de assemblies, profiling o métricas con OpenTelemetry, aunque no diga la palabra "performance". Also use for Blazor performance, rendering optimization, download size, WASM runtime tuning.
---

# Blazor performance

Guía basada en la documentación oficial de Microsoft Learn (Blazor performance best practices, .NET 10). Sirve para **escribir** componentes eficientes y para **revisar** código existente.

## Principio rector: medir antes de optimizar

La mayoría de los componentes no necesitan optimización agresiva. Las páginas con `@page`, diálogos y formularios de alto nivel aparecen de uno en uno y solo se re-renderizan por gestos del usuario; ahí se puede usar cualquier característica del framework sin preocuparse.

Los problemas reales aparecen cuando algo **se repite a escala**: grids con cientos de filas o miles de celdas, formularios enormes con cientos de inputs, gráficos con muchísimos puntos, listas de miles de elementos. Concentra el esfuerzo ahí.

Cuando hay varias alternativas, haz benchmark (o perfila) para decidir. Las ganancias de micro-optimizaciones como `SetParametersAsync` manual suelen ser pequeñas frente a otros costos.

## Cómo usar este skill

1. Identifica el síntoma o la tarea en la tabla.
2. Lee el archivo de referencia indicado (solo el que haga falta).
3. Al revisar código, reporta hallazgos por impacto (de mayor a menor) y no propongas optimizaciones en componentes que no se repiten a escala.

| Síntoma / tarea | Técnica | Referencia |
|---|---|---|
| Lista o tabla con miles de filas, UI lenta | `Virtualize<TItem>`, inline de hijos | `references/rendering.md` |
| Un evento re-renderiza demasiado árbol | Parámetros inmutables, `ShouldRender` | `references/rendering.md` |
| Miles de instancias de un componente pequeño | Inline en el padre, `RenderFragment` | `references/rendering.md` |
| Muchos `[CascadingParameter]` | `IsFixed="true"` | `references/rendering.md` |
| Eventos que disparan sin parar (`onmousemove`, `onscroll`) | Throttle vía JS interop | `references/rendering.md` |
| Handler que no cambia estado pero re-renderiza | `IHandleEvent` / `AsNonRenderingEventHandler` | `references/rendering.md` |
| Lambdas en bucles con muchos botones | Delegados precreados + `@key` | `references/rendering.md` |
| Bundle WASM pesado, descarga lenta | Trimming, lazy load, invariant globalization, compresión, relinking | `references/wasm-size-and-runtime.md` |
| CPU intensiva en el cliente, AOT, heap en móviles, SIMD | AOT, `WasmStripILAfterAOT`, `EmccMaximumHeapSize` | `references/wasm-size-and-runtime.md` |
| Muchas llamadas a JS, rendimiento de interop | Agrupar llamadas, llamadas síncronas, `[JSImport]`/`[JSExport]` | `references/js-interop-and-diagnostics.md` |
| Medir en producción o perfilar en el navegador | Métricas/tracing OpenTelemetry, `WasmProfilers` | `references/js-interop-and-diagnostics.md` |

## Reglas de oro (resumen)

### Rendering
- **Parámetros de tipos inmutables** (`string`, `int`, `bool`, `DateTime`): Blazor detecta que no cambiaron y se salta el re-render del hijo. Los objetos complejos y `RenderFragment` se asumen potencialmente mutables y siempre disparan re-render.
- **`ShouldRender() => false`** (o con comparación manual en `OnParametersSet`) solo en subárboles costosos que causan lag, o en componentes puramente visuales que no cambian tras el primer render.
- **Evita miles de instancias de componentes**: cada instancia cuesta memoria y CPU (~0.06 ms por instancia en una prueba en WASM; 2,000 instancias extra ≈ 0.12 s). Si un componente solo existe para reutilizar markup, conviértelo en un `RenderFragment` definido en `@code`, o inclúyelo directamente en el padre.
- **Cada parámetro tiene costo** cuando el componente se repite a escala (~15 ms por parámetro en 4,000 celdas). Agrupa en una clase de opciones compartida, pero ten en cuenta que pasar un objeto no primitivo siempre dispara re-render.
- **`CascadingValue`: pon `IsFixed="true"`** siempre que el valor no cambie (incluido `Value="this"`). Sin eso, cada receptor crea una suscripción y el costo es mucho mayor que un `[Parameter]`.
- **Evita `CaptureUnmatchedValues` / `@attributes`** en componentes que se repiten a escala; es costoso (empareja todos los parámetros y resuelve atributos duplicados).
- **`SetParametersAsync` manual**: solo en casos extremos y tras benchmark. En .NET 10 la mejora típica es <~10% incluso con 10,000+ instancias, porque la asignación por reflexión ya está optimizada.
- **Eventos de alta frecuencia**: no los enlaces directamente con `@onmousemove`/`@onscroll` si no necesitas cada disparo; registra un callback con throttle vía JS interop.
- **Handlers sin cambio de estado**: evita el `StateHasChanged` automático con `IHandleEvent`. Ojo: este enfoque no propaga excepciones a `ErrorBoundary`.
- **Lambdas en bucles grandes**: recrear delegados en cada render es caro; precrea los delegados (por ejemplo, una colección de objetos con su `Action`) y usa `@key`.

### Tamaño de descarga (WASM)
- Usa **`System.Text.Json`** (el interop de Blazor ya depende de él; no agregues otra librería JSON).
- **Trimming IL** en publicación `Release`; **lazy load** de assemblies por ruta.
- **Desactiva lo que no uses**: `InvariantGlobalization` y `InvariantTimezone` si no necesitas localización/zonas horarias.
- **Verifica la compresión** en producción (pestaña Network: `Content-Encoding: br` o `gz`). Blazor comprime estáticamente al publicar, pero el servidor debe servir esos archivos.
- **Runtime relinking** (requiere `wasm-tools`) se aplica solo al publicar en `Release`; protege los métodos `[JSInvokable]` de instancia para que el trimmer no los elimine.

### Runtime WASM
- **AOT** da mejor rendimiento de ejecución en trabajo intensivo de CPU, a cambio de una descarga más grande.
- **`WasmStripILAfterAOT`** reduce `_framework`; desactívalo si rompe la app.
- En navegadores móviles (sobre todo Safari iOS) puede hacer falta bajar **`EmccMaximumHeapSize`**.
- Edge con "enhanced security" puede degradar WASM: agrega el sitio como excepción.

### JS interop
- Cada llamada es asíncrona y serializa a JSON; en Blazor Server además cruza la red. **Agrupa llamadas** en una sola función JS en lugar de llamar en bucle.
- En código **solo WASM**, las llamadas síncronas (`IJSInProcessRuntime`, `DotNet.invokeMethod`) tienen menos overhead y evitan estados intermedios, pero rompen la compatibilidad con render modes de servidor.
- Prefiere **`[JSImport]`/`[JSExport]`** en WASM (.NET 7+): mejor rendimiento y estabilidad.

### Observabilidad
- Métricas y tracing de Blazor (.NET 10+) con OpenTelemetry; perfilado en DevTools con `WasmProfilers`. **Nunca publiques a producción con profilers activos.**

## Al revisar código: checklist rápido

1. ¿Hay un bucle que renderiza componentes hijos por cada fila/celda con miles de elementos? → `Virtualize` o inline.
2. ¿Hay `@attributes`/`CaptureUnmatchedValues` en un componente repetido a escala?
3. ¿Hay `CascadingValue` sin `IsFixed` cuyo valor nunca cambia?
4. ¿Se pasan objetos nuevos como parámetros en cada render a hijos costosos (se pierde la detección de cambios)?
5. ¿Hay lambdas `@onclick="@(e => ...)"` dentro de bucles grandes?
6. ¿Hay `StateHasChanged()` innecesarios, o handlers que no cambian estado pero re-renderizan?
7. ¿Hay llamadas a JS en bucle que puedan convertirse en una sola?
8. ¿El `.csproj` tiene globalización invariante, trimming y compresión verificados (si aplica)?

Si ninguna de estas señales aparece, probablemente no hay nada que optimizar: dilo explícitamente en lugar de inventar cambios.
