---
inclusion: always
---

# Accesibilidad (WCAG 2.1 AA) y diseño responsive

Estos criterios se aplican a **cada pantalla, formulario y componente** que se genere. Son el mínimo obligatorio del reto (requisitos 7 y 8).

## Estructura y semántica
- `<html lang="es">` en todas las páginas. `<title>` único y descriptivo: `Página – Nombre de la entidad`.
- Primer elemento interactivo del layout: enlace «Saltar al contenido» que apunta a `<main id="contenido">`.
- Regiones: `<header>`, `<nav aria-label="…">`, `<main>`, `<footer>`.
- Una sola `<h1>` por página. Los encabezados no saltan niveles (`h1` → `h2` → `h3`).
- Se usa HTML nativo (`button`, `a`, `table`, `label`) antes que `div` con roles ARIA.
- Tablas de datos con `<caption>`, `<th scope="col">` y `<th scope="row">` donde corresponda.

## Teclado y foco
- Todo es operable solo con teclado, en un orden de tabulación lógico. Sin `tabindex` positivo.
- Foco visible en todo elemento interactivo: contorno sólido de 3 px con contraste ≥ 3:1 frente al fondo. Nunca `outline: none` sin sustituto.
- No hay trampas de teclado. Los mensajes de error o estado se anuncian con `role="alert"` o `aria-live="polite"`.

## Color y contraste
- Texto normal: contraste ≥ **4,5:1**. Texto grande (≥ 24 px, o ≥ 18,66 px en negrita) e iconos: ≥ 3:1.
- La información nunca se transmite solo con color. Los errores llevan texto e icono.
- Los pares de color se definen como variables CSS en un único sitio y se comprueban antes de usarlos.

## Formularios
- Cada campo tiene `<label for>` visible. Los placeholders no sustituyen a la etiqueta.
- Los campos obligatorios se indican con texto («obligatorio»), no solo con asterisco o color.
- Los errores de validación:
  - resumen al principio del formulario con `role="alert"` y enlaces a cada campo con error;
  - mensaje de texto junto al campo, vinculado con `aria-describedby`, y `aria-invalid="true"` en el campo.
- Se usa `autocomplete` adecuado (`name`, `street-address`, etc.) cuando aplica.
- La casilla de consentimiento está **desmarcada por defecto**.

## Imágenes y contenido no textual
- Imagen informativa: `alt` descriptivo. Imagen decorativa: `alt=""`.
- Sin audio ni vídeo que se reproduzcan solos. Sin contenido parpadeante.
- Respetar `prefers-reduced-motion` (sin animaciones si está activo).

## Responsive
- Mobile-first. Sin anchos fijos en píxeles para contenedores. Sin desplazamiento horizontal desde **320 px** de ancho.
- `<meta name="viewport" content="width=device-width, initial-scale=1">`. No se bloquea el zoom.
- Controles interactivos de al menos **44 × 44 px** (botones, enlaces de navegación, casillas).
- Texto con unidades relativas (`rem`). Debe poder ampliarse al 200 % sin perder contenido.
- Puntos de corte: 768 px (tableta) y 1024 px (escritorio).
- Tablas anchas: por debajo de 768 px cada fila se apila como bloque con etiquetas (`data-label`), o el contenedor tiene `overflow-x: auto` con foco accesible.
- El certificado tiene hoja de estilos `@media print` propia: sin menús, sin pie interactivo, tipografía legible y saltos de página controlados.

## Comprobación antes de dar una pantalla por terminada
1. Se recorre completa con Tab y Shift+Tab.
2. Se ve bien a 320 px y a 1280 px.
3. Los errores de formulario se leen junto al campo.
4. axe (o el analizador definido en `tasks.md`) no reporta incidencias críticas ni serias.
