<p align="center">
  <img src="assets/logo.png" alt="BlazorSugar Logo" width="160" />
</p>

# BlazorSugar 🍬

> **Componentes UI Modernos para .NET Blazor** — Componentes elegantes, compuestos y de altísimo rendimiento impulsados por **Tailwind CSS v4** y tokens semánticos en espacio de color **OKLCH**.

---

## ✨ Características

- 🎨 **Diseño Moderno & Minimalista**: Lenguaje visual contemporáneo, superficies elevadas, bordes sutiles y micro-interacciones pulidas.
- ⚡ **Tailwind CSS v4 Nativo**: Construido con `@theme`, `@layer base` y `@source` en Tailwind v4.3+. Cero dependencias pesadas en tiempo de ejecución.
- 🌈 **Espacio de color OKLCH**: Paleta semántica con transiciones perfectas entre modo claro, modo oscuro y temas como *Glass*.
- 🧩 **Arquitectura Compound & Dual**: Úsalo con parámetros rápidos (`<SugarCard Title="..."/>`) o composición completa (`<SugarCardHeader>`, `<SugarCardBody>`, `<SugarCardFooter>`).
- 🛡️ **Integración .NET de Primera Clase**: Totalmente compatible con `EditForm`, `InputBase<T>`, `@bind-Value`, `DataAnnotations` y validación automática.
- 🚀 **Multi-Render Mode**: Compatible con Static SSR, Interactive Server, Interactive WebAssembly y Blazor Hybrid.
- 📦 **Static Web Assets**: Incluye CSS y micro-runtime JS compilados y autocontenidos.

---

## 🚀 Instalación

```bash
dotnet add package BlazorSugar --version 0.1.0-preview
```

### 1. Registra los servicios en `Program.cs`

```csharp
using BlazorSugar.Extensions;

builder.Services.AddBlazorSugar();
```

### 2. Agrega los estilos y scripts en `App.razor`

```html
<head>
    <link rel="stylesheet" href="_content/BlazorSugar/blazorsugar.css" />
    <script type="module" src="_content/BlazorSugar/blazorsugar.js"></script>
</head>
```

### 3. Importa los namespaces en `_Imports.razor`

```razor
@using BlazorSugar.Common
@using BlazorSugar.Components.Buttons
@using BlazorSugar.Components.Layout
@using BlazorSugar.Components.Feedback
@using BlazorSugar.Components.Forms
@using BlazorSugar.Components.Overlays
@using BlazorSugar.Components.Collections
@using BlazorSugar.Components.DateTime
@using BlazorSugar.Components.Data
@using BlazorSugar.Components.Charts
@using BlazorSugar.Components.Navigation
@using BlazorSugar.Services
@using BlazorSugar.Extensions
```

---

## 📄 Licencia & Repositorio

- **Repositorio**: [https://github.com/EdwinAbreu47/BlazorSugar](https://github.com/EdwinAbreu47/BlazorSugar)
- **Licencia**: MIT © [Edwin Abreu](https://github.com/EdwinAbreu47) &amp; BlazorSugar Contributors
