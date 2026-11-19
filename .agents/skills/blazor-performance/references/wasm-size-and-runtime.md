# Blazor WebAssembly: tamaño de descarga y runtime

## Contenido
1. Tamaño de descarga
2. Runtime WASM

## 1. Tamaño de descarga

### System.Text.Json
El interop JS de Blazor depende de `System.Text.Json` (rápido, pocas asignaciones). Usarlo no suma payload frente a agregar otra librería JSON. Si hay `Newtonsoft.Json`, migra (guía: "How to migrate from Newtonsoft.Json to System.Text.Json").

### Trimming IL (solo cliente)
Recorta código no usado de los binarios en publicación `Release`. Ver "Configure the Trimmer for ASP.NET Core Blazor".

### Lazy load de assemblies (solo cliente)
Carga assemblies en runtime solo cuando una ruta los necesita ("Lazy load assemblies in ASP.NET Core Blazor WebAssembly").

### Compresión (solo WASM)
Al publicar, la salida se comprime estáticamente (quita el costo de compresión en runtime). **El servidor debe hacer content negotiation y servir los archivos comprimidos.** Tras desplegar, verifica en DevTools → Network que los archivos lleguen con `Content-Encoding: br` (Brotli) o `gz`. Si no, revisa la guía "Host and deploy ASP.NET Core Blazor WebAssembly".

### Desactivar funciones no usadas (solo cliente)
Si la app no necesita localización, usa la cultura invariante (basada en `en-US`):

```xml
<PropertyGroup>
  <InvariantGlobalization>true</InvariantGlobalization>
</PropertyGroup>
```

Con globalización invariante solo se usan nombres de zona horaria no localizados. Para recortar código y datos de zonas horarias (.NET 8+):

```xml
<PropertyGroup>
  <InvariantTimezone>true</InvariantTimezone>
</PropertyGroup>
```

`<BlazorEnableTimeZoneSupport>` sobrescribe un `<InvariantTimezone>` anterior; se recomienda eliminar esa propiedad.

Desactivar la globalización reduce de forma muy marcada el tamaño tras el relinking.

## 2. Runtime WASM

### Runtime relinking
`dotnet.wasm` (el runtime .NET en WebAssembly) es de las partes más grandes de la descarga. El relinking recorta código de runtime no usado. Requiere las herramientas de build WASM:

```
dotnet workload install wasm-tools
```

Se ejecuta automáticamente al **publicar** en `Release`. Importante: el relinking recorta los métodos .NET de instancia invocables desde JS (`[JSInvokable]`) si no están protegidos; ver "Avoid trimming JavaScript-invokable .NET methods".

### AOT (ahead-of-time)
Compila el código .NET directamente a WebAssembly nativo. La app es más grande y tarda más en descargarse, pero suele rendir mejor en ejecución, sobre todo con tareas intensivas de CPU. Evalúa el tradeoff según la app (una app de gestión interna con poca CPU puede no necesitarlo).

### Quitar IL tras AOT (.NET 8+)
Reduce el tamaño de `_framework` eliminando el IL de métodos ya compilados con AOT:

```xml
<PropertyGroup>
  <RunAOTCompilation>true</RunAOTCompilation>
  <WasmStripILAfterAOT>true</WasmStripILAfterAOT>
</PropertyGroup>
```

No todos los métodos se pueden recortar (el intérprete aún necesita algunos). Si impide que la app funcione, ponlo en `false`; los problemas se reportan en dotnet/runtime.

### Heap en navegadores móviles
Para navegadores móviles, especialmente Safari en iOS, puede hacer falta reducir la memoria máxima con la propiedad MSBuild `EmccMaximumHeapSize` (ver "Decrease maximum heap size for some mobile device browsers" en la guía de hosting de WASM).

### SIMD
Blazor usa WebAssembly SIMD para acelerar cálculos vectorizados. En .NET 8+ está activo por defecto; desactívalo solo si apuntas a navegadores antiguos o móviles sin soporte:

```xml
<PropertyGroup>
  <WasmEnableSIMD>false</WasmEnableSIMD>
</PropertyGroup>
```

(En .NET 7 y anteriores había que habilitarlo con `true`.)

### Microsoft Edge con "enhanced security"
El intérprete Wasm de Edge en modo de seguridad mejorada puede rendir peor. Si la app se degrada, agrega el sitio como excepción para salir de ese modo.
