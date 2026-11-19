// BlazorSugar Micro-runtime ESM
export class SugarRuntime {
  static initTheme() {
    const saved = localStorage.getItem('sugar-theme') || 'system';
    this.applyTheme(saved);

    window.matchMedia('(prefers-color-scheme: dark)').addEventListener('change', () => {
      if ((localStorage.getItem('sugar-theme') || 'system') === 'system') {
        this.applyTheme('system');
      }
    });
  }

  static setTheme(theme) {
    localStorage.setItem('sugar-theme', theme);
    this.applyTheme(theme);
  }

  static getTheme() {
    return localStorage.getItem('sugar-theme') || 'system';
  }

  static applyTheme(theme) {
    const root = document.documentElement;
    let effective = theme;
    if (theme === 'system') {
      effective = window.matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light';
    }

    if (effective === 'dark') {
      root.classList.add('dark');
      root.classList.remove('light');
      root.setAttribute('data-theme', 'dark');
    } else {
      root.classList.add('light');
      root.classList.remove('dark');
      root.setAttribute('data-theme', effective === 'glass' ? 'glass' : 'light');
    }
  }

  static copyToClipboard(text) {
    if (navigator.clipboard) {
      return navigator.clipboard.writeText(text);
    }
    return Promise.reject("Clipboard API not available");
  }

  static trapFocus(element) {
    if (!element) return () => {};
    const focusable = element.querySelectorAll('button, [href], input, select, textarea, [tabindex]:not([tabindex="-1"])');
    const first = focusable[0];
    const last = focusable[focusable.length - 1];

    const handler = (e) => {
      if (e.key !== 'Tab') return;
      if (e.shiftKey) {
        if (document.activeElement === first) {
          last?.focus();
          e.preventDefault();
        }
      } else {
        if (document.activeElement === last) {
          first?.focus();
          e.preventDefault();
        }
      }
    };

    element.addEventListener('keydown', handler);
    first?.focus();

    return () => element.removeEventListener('keydown', handler);
  }

  static registerOutsideClick(element, dotNetHelper, methodName = "OnOutsideClick") {
    if (!element) return;
    const handler = (e) => {
      if (!element.contains(e.target)) {
        dotNetHelper.invokeMethodAsync(methodName);
      }
    };
    // Delay listener to avoid current trigger click closing it immediately
    setTimeout(() => {
      document.addEventListener('click', handler);
    }, 10);

    return {
      dispose: () => document.removeEventListener('click', handler)
    };
  }
}

// Auto-initialize theme on script load
if (typeof window !== 'undefined') {
  SugarRuntime.initTheme();
  window.SugarRuntime = SugarRuntime;
}
