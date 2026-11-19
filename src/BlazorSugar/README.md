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

### 2. Agrega los estilos en tu `App.razor` (o `index.html`)

```html
<link rel="stylesheet" href="_content/BlazorSugar/blazorsugar.css" />
<script type="module" src="_content/BlazorSugar/blazorsugar.js"></script>
```

### 3. Importa los componentes en `_Imports.razor`

```razor
@using BlazorSugar.Common
@using BlazorSugar.Components.Buttons
@using BlazorSugar.Components.Layout
@using BlazorSugar.Components.Feedback
@using BlazorSugar.Components.Forms
@using BlazorSugar.Components.Overlays
@using BlazorSugar.Services
```

---

## 💻 Ejemplos de Uso

### Botón con Variante Semántica y Loading

```razor
<SugarButton Variant="SugarVariant.Primary" OnClick="HandleSubmit">
    Guardar Cambios
</SugarButton>
```

### Card Compuesto con Acciones de Cabecera

```razor
<SugarCard Title="Detalles de Facturación" Subtitle="Gestiona tu suscripción activa">
    <HeaderAction>
        <SugarChip Text="Activo" Color="SugarColor.Success" />
    </HeaderAction>
    <ChildContent>
        <p class="text-sm text-muted">Próximo cobro: 1 de Diciembre</p>
    </ChildContent>
    <FooterContent>
        <SugarButton Variant="SugarVariant.Outline" Size="SugarSize.Sm">Cancelar</SugarButton>
        <SugarButton Variant="SugarVariant.Primary" Size="SugarSize.Sm">Actualizar Plan</SugarButton>
    </FooterContent>
</SugarCard>
```

### Modal Accesible con Animación

```razor
<SugarButton Variant="SugarVariant.Primary" OnClick="@(() => isOpen = true)">
    Abrir Diálogo
</SugarButton>

<SugarModal Title="Confirmar Acción" @bind-IsOpen="isOpen">
    <ChildContent>
        <p>¿Estás seguro de que deseas continuar?</p>
    </ChildContent>
    <FooterContent>
        <SugarButton Variant="SugarVariant.Outline" OnClick="@(() => isOpen = false)">Cancelar</SugarButton>
        <SugarButton Variant="SugarVariant.Primary" OnClick="Confirm">Aceptar</SugarButton>
    </FooterContent>
</SugarModal>

@code {
    private bool isOpen;
}
```

---

## 📄 Licencia

Licenciado bajo [MIT License](LICENSE).
