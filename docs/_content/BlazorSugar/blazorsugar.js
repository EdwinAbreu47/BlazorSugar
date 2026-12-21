// BlazorSugar Micro-runtime ESM + MapLibre GL (mapcn) Engine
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

    if (window.SugarMapInterop) {
      window.SugarMapInterop.syncTheme(effective === 'dark' ? 'dark' : 'light');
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
    setTimeout(() => {
      document.addEventListener('click', handler);
    }, 10);

    return {
      dispose: () => document.removeEventListener('click', handler)
    };
  }
}

export class SugarMapInterop {
  static instances = new Map();
  static loadingPromise = null;

  static STYLES = {
    dark: 'https://basemaps.cartocdn.com/gl/dark-matter-gl-style/style.json',
    light: 'https://basemaps.cartocdn.com/gl/positron-gl-style/style.json',
    voyager: 'https://basemaps.cartocdn.com/gl/voyager-gl-style/style.json'
  };

  static ensureMapLibre() {
    if (window.maplibregl) {
      return Promise.resolve(window.maplibregl);
    }
    if (this.loadingPromise) {
      return this.loadingPromise;
    }

    this.loadingPromise = new Promise((resolve, reject) => {
      if (!document.getElementById('sugar-maplibre-css')) {
        const link = document.createElement('link');
        link.id = 'sugar-maplibre-css';
        link.rel = 'stylesheet';
        link.href = 'https://unpkg.com/maplibre-gl@4.7.1/dist/maplibre-gl.css';
        document.head.appendChild(link);
      }

      const script = document.createElement('script');
      script.src = 'https://unpkg.com/maplibre-gl@4.7.1/dist/maplibre-gl.js';
      script.async = true;
      script.onload = () => resolve(window.maplibregl);
      script.onerror = (err) => reject(err);
      document.head.appendChild(script);
    });

    return this.loadingPromise;
  }

  static resolveStyleUrl(styleKey) {
    if (!styleKey || styleKey === 'auto') {
      const isDark = document.documentElement.classList.contains('dark');
      return isDark ? this.STYLES.dark : this.STYLES.light;
    }
    return this.STYLES[styleKey] || styleKey;
  }

  static async initMap(containerId, config, dotNetRef) {
    try {
      const maplibregl = await this.ensureMapLibre();
      const container = document.getElementById(containerId);
      if (!container || !maplibregl) return false;

      if (this.instances.has(containerId)) {
        this.destroyMap(containerId);
      }

      const styleUrl = this.resolveStyleUrl(config.basemap);
      const map = new maplibregl.Map({
        container: container,
        style: styleUrl,
        center: [config.centerLng ?? -69.9312, config.centerLat ?? 18.4861],
        zoom: config.zoom ?? 12.5,
        pitch: config.pitch ?? 35,
        bearing: config.bearing ?? 0,
        attributionControl: false
      });

      const state = {
        map,
        config,
        dotNetRef,
        htmlMarkers: [],
        userMarker: null
      };

      this.instances.set(containerId, state);

      map.on('load', () => {
        this.applyOverlays(containerId);
      });

      map.on('moveend', () => {
        if (dotNetRef) {
          const c = map.getCenter();
          dotNetRef.invokeMethodAsync('OnCameraMovedFromJs',
            Number(c.lng.toFixed(4)),
            Number(c.lat.toFixed(4)),
            Number(map.getZoom().toFixed(1)),
            Number(map.getBearing().toFixed(0))
          ).catch(() => {});
        }
      });

      return true;
    } catch (e) {
      console.warn('SugarMapInterop initMap fallback:', e);
      return false;
    }
  }

  static updateMapData(containerId, config) {
    const state = this.instances.get(containerId);
    if (!state) return;
    const prevBasemap = state.config.basemap;
    state.config = config;

    if (prevBasemap !== config.basemap) {
      const styleUrl = this.resolveStyleUrl(config.basemap);
      state.map.setStyle(styleUrl);
      state.map.once('styledata', () => {
        this.applyOverlays(containerId);
      });
    } else {
      if (state.map.isStyleLoaded()) {
        this.applyOverlays(containerId);
      }
    }
  }

  static applyOverlays(containerId) {
    const state = this.instances.get(containerId);
    if (!state || !state.map) return;

    const { map, config, dotNetRef } = state;

    // 1. Clear old HTML markers
    state.htmlMarkers.forEach(m => m.remove());
    state.htmlMarkers = [];

    // 2. Render Geofence Polygon Layer (mapcn polygon primitive)
    const polySourceId = 'sugar-polygon-src';
    const polyFillId = 'sugar-polygon-fill';
    const polyLineId = 'sugar-polygon-line';

    if (map.getLayer(polyFillId)) map.removeLayer(polyFillId);
    if (map.getLayer(polyLineId)) map.removeLayer(polyLineId);
    if (map.getSource(polySourceId)) map.removeSource(polySourceId);

    if (config.showPolygon && config.polygonCoords && config.polygonCoords.length >= 3) {
      const ring = [...config.polygonCoords, config.polygonCoords[0]];
      map.addSource(polySourceId, {
        type: 'geojson',
        data: {
          type: 'Feature',
          geometry: {
            type: 'Polygon',
            coordinates: [ring]
          }
        }
      });

      map.addLayer({
        id: polyFillId,
        type: 'fill',
        source: polySourceId,
        paint: {
          'fill-color': '#3b82f6',
          'fill-opacity': 0.16
        }
      });

      map.addLayer({
        id: polyLineId,
        type: 'line',
        source: polySourceId,
        paint: {
          'line-color': '#3b82f6',
          'line-width': 2.5,
          'line-dasharray': [2, 2]
        }
      });
    }

    // 3. Render Route Line Layer (mapcn route primitive)
    const routeSourceId = 'sugar-route-src';
    const routeCasingId = 'sugar-route-casing';
    const routeLineId = 'sugar-route-line';

    if (map.getLayer(routeLineId)) map.removeLayer(routeLineId);
    if (map.getLayer(routeCasingId)) map.removeLayer(routeCasingId);
    if (map.getSource(routeSourceId)) map.removeSource(routeSourceId);

    if (config.showRoute && config.routeCoords && config.routeCoords.length >= 2) {
      map.addSource(routeSourceId, {
        type: 'geojson',
        data: {
          type: 'Feature',
          geometry: {
            type: 'LineString',
            coordinates: config.routeCoords
          }
        }
      });

      map.addLayer({
        id: routeCasingId,
        type: 'line',
        source: routeSourceId,
        layout: { 'line-join': 'round', 'line-cap': 'round' },
        paint: {
          'line-color': '#3b82f6',
          'line-width': 8,
          'line-opacity': 0.25
        }
      });

      map.addLayer({
        id: routeLineId,
        type: 'line',
        source: routeSourceId,
        layout: { 'line-join': 'round', 'line-cap': 'round' },
        paint: {
          'line-color': '#3b82f6',
          'line-width': 4,
          'line-opacity': 0.95
        }
      });
    }

    // 4. Render Heatmap / Density Layer
    const heatSourceId = 'sugar-heat-src';
    const heatLayerId = 'sugar-heat-layer';

    if (map.getLayer(heatLayerId)) map.removeLayer(heatLayerId);
    if (map.getSource(heatSourceId)) map.removeSource(heatSourceId);

    if (config.showHeatmap && config.markers && config.markers.length > 0) {
      map.addSource(heatSourceId, {
        type: 'geojson',
        data: {
          type: 'FeatureCollection',
          features: config.markers.map(m => ({
            type: 'Feature',
            properties: { weight: m.weight || 1 },
            geometry: { type: 'Point', coordinates: [m.lng, m.lat] }
          }))
        }
      });

      map.addLayer({
        id: heatLayerId,
        type: 'heatmap',
        source: heatSourceId,
        paint: {
          'heatmap-weight': 1,
          'heatmap-intensity': 1.4,
          'heatmap-radius': 42,
          'heatmap-opacity': 0.65,
          'heatmap-color': [
            'interpolate', ['linear'], ['heatmap-density'],
            0, 'rgba(59,130,246,0)',
            0.25, 'rgba(59,130,246,0.45)',
            0.55, 'rgba(16,185,129,0.75)',
            0.85, 'rgba(245,158,11,0.9)',
            1, 'rgba(239,68,68,0.98)'
          ]
        }
      });
    }

    // 5. Render Anchored HTML Markers (mapcn MapMarker + MarkerContent + MarkerLabel)
    if (config.markers && Array.isArray(config.markers)) {
      config.markers.forEach(m => {
        const el = document.createElement('div');
        el.className = 'sugar-map-marker-wrapper';
        const isSelected = config.selectedId === m.id;
        const dotColor = m.colorHex || '#3b82f6';

        el.innerHTML = `
          <div style="display:flex;flex-direction:column;align-items:center;cursor:pointer;user-select:none;">
            <div style="position:relative;display:flex;align-items:center;justify-content:center;">
              <span style="position:absolute;width:28px;height:28px;border-radius:9999px;background:${dotColor};opacity:0.35;animation:ping 1.8s cubic-bezier(0,0,0.2,1) infinite;"></span>
              <div style="position:relative;min-width:26px;height:26px;padding:0 6px;border-radius:9999px;background:${dotColor};border:2px solid #ffffff;box-shadow:0 4px 12px rgba(0,0,0,0.35);display:flex;align-items:center;justify-content:center;color:#fff;font-size:12px;font-weight:800;transform:${isSelected ? 'scale(1.22)' : 'scale(1)'};transition:transform 0.15s ease;">
                ${m.icon || '●'}
              </div>
            </div>
            <div style="margin-top:4px;padding:2px 7px;border-radius:8px;font-size:10px;font-weight:700;white-space:nowrap;background:${isSelected ? dotColor : 'rgba(15,23,42,0.88)'};color:#ffffff;border:1px solid rgba(255,255,255,0.2);box-shadow:0 2px 8px rgba(0,0,0,0.25);">
              ${m.name}
            </div>
          </div>
        `;

        el.addEventListener('click', (e) => {
          e.stopPropagation();
          map.flyTo({
            center: [m.lng, m.lat],
            zoom: Math.max(map.getZoom(), 13.5),
            pitch: 42,
            speed: 1.15
          });
          if (dotNetRef) {
            dotNetRef.invokeMethodAsync('OnMarkerSelectedFromJs', m.id).catch(() => {});
          }
        });

        const markerObj = new window.maplibregl.Marker({ element: el, anchor: 'center' })
          .setLngLat([m.lng, m.lat])
          .addTo(map);

        state.htmlMarkers.push(markerObj);
      });
    }
  }

  static flyTo(containerId, lng, lat, zoom = 13.8, pitch = 40, bearing = 0) {
    const state = this.instances.get(containerId);
    if (!state || !state.map) return;
    state.map.flyTo({
      center: [lng, lat],
      zoom,
      pitch,
      bearing,
      speed: 1.25
    });
  }

  static zoomIn(containerId) {
    const state = this.instances.get(containerId);
    if (state?.map) state.map.zoomIn({ duration: 250 });
  }

  static zoomOut(containerId) {
    const state = this.instances.get(containerId);
    if (state?.map) state.map.zoomOut({ duration: 250 });
  }

  static resetNorth(containerId) {
    const state = this.instances.get(containerId);
    if (state?.map) state.map.easeTo({ bearing: 0, pitch: 0, duration: 400 });
  }

  static rotatePitch(containerId) {
    const state = this.instances.get(containerId);
    if (!state?.map) return;
    const nextPitch = state.map.getPitch() < 20 ? 48 : 0;
    const nextBearing = nextPitch > 0 ? -18 : 0;
    state.map.easeTo({ pitch: nextPitch, bearing: nextBearing, duration: 500 });
  }

  static locateUser(containerId, dotNetRef) {
    const state = this.instances.get(containerId);
    if (!state?.map) return;

    if (navigator.geolocation) {
      navigator.geolocation.getCurrentPosition(
        (pos) => {
          const lng = pos.coords.longitude;
          const lat = pos.coords.latitude;
          state.map.flyTo({ center: [lng, lat], zoom: 14.5, pitch: 40, speed: 1.3 });
          if (dotNetRef) {
            dotNetRef.invokeMethodAsync('OnUserLocatedFromJs', Number(lng.toFixed(4)), Number(lat.toFixed(4))).catch(() => {});
          }
        },
        () => {
          // Fallback to default active hub if geolocation permission denied
          const c = state.map.getCenter();
          state.map.flyTo({ center: [c.lng, c.lat], zoom: 14, pitch: 45, speed: 1.2 });
        }
      );
    }
  }

  static toggleFullscreen(wrapperId) {
    const el = document.getElementById(wrapperId);
    if (!el) return;
    if (!document.fullscreenElement) {
      el.requestFullscreen?.().catch(() => {});
    } else {
      document.exitFullscreen?.().catch(() => {});
    }
  }

  static syncTheme(effectiveTheme) {
    this.instances.forEach((state, containerId) => {
      if (!state.config.basemap || state.config.basemap === 'auto') {
        const styleUrl = effectiveTheme === 'dark' ? this.STYLES.dark : this.STYLES.light;
        state.map.setStyle(styleUrl);
        state.map.once('styledata', () => {
          this.applyOverlays(containerId);
        });
      }
    });
  }

  static destroyMap(containerId) {
    const state = this.instances.get(containerId);
    if (state) {
      state.htmlMarkers.forEach(m => m.remove());
      state.map?.remove();
      this.instances.delete(containerId);
    }
  }
}

// Auto-initialize theme & map interop on script load
if (typeof window !== 'undefined') {
  SugarRuntime.initTheme();
  window.SugarRuntime = SugarRuntime;
  window.SugarMapInterop = SugarMapInterop;
}
