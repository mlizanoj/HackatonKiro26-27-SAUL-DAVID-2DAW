<p align="center">
  <img src="images/aws-logo.png" alt="Logotipo de AWS" height="60">
  &nbsp;&nbsp;&nbsp;&nbsp;
  <img src="images/cfp-logo.png" alt="Logotipo de Campus Digital FP" height="60">
  &nbsp;&nbsp;&nbsp;&nbsp;
  <img src="images/apser-logo.png" alt="Logotipo de Apser" height="60">
</p>

# Donaciones con certificado fiscal

Prototipo web para que una ONG registre las donaciones en dinero que recibe y emita certificados válidos para que cada persona donante se deduzca su aportación en el IRPF (artículo 24 de la Ley 49/2002).

Proyecto del Hackathon Kiro AWS × Campus Digital FP. El enunciado completo del reto está en [docs/briefing.md](docs/briefing.md).

## A quién ayuda

Las entidades sociales pequeñas suelen preparar a mano, con hojas de cálculo y procesadores de texto, los certificados que sus donantes necesitan para la declaración de la renta. Este prototipo reúne en una sola herramienta la ficha fiscal de la entidad, los donantes y sus donaciones, y genera el certificado individual o anual listo para imprimir, con las menciones que exige la ley y numeración correlativa.

## Arranque

Requisitos: Windows 10 u 11 y el SDK de .NET 9 o superior. No hace falta instalar ningún paquete: la aplicación usa el SQLite que incluye Windows (`winsqlite3.dll`).

```powershell
$env:DONATIONS_ADMIN_USER = "admin"
$env:DONATIONS_ADMIN_PASSWORD = "elija-una-clave-larga"
dotnet run --project src/Donations.Web
```

1. Espere al mensaje `Now listening on: http://localhost:5080` y deje la ventana abierta.
2. Abra http://localhost:5080 y pulse **Acceder**.
3. Si no definió las variables de entorno, el usuario es `admin` y la contraseña aleatoria se muestra una sola vez en la consola al arrancar.

La primera vez se cargan datos ficticios de demostración. Se controla con `Demo:Seed` en `src/Donations.Web/appsettings.json`. La base de datos se crea en `data/donations.db` y no se versiona; bórrela para empezar de cero.

### Recorrido de la demo

1. **Panel**: totales recaudados, donaciones, donantes, certificados y recaudación por mes.
2. **Ficha de la entidad**: denominación, NIF, domicilio, misión, correo, destino de las donaciones y acogida a la Ley 49/2002.
3. **Donantes → Registrar donante**: persona física (DNI o NIE) o jurídica (CIF), con información básica de privacidad y casilla de aceptación sin marcar.
4. **Donaciones → Registrar donación**: fecha, importe y forma de pago.
5. **Emitir certificado**: certificado individual numerado. **Imprimir certificado** abre el diálogo de impresión.
6. **Donante**: histórico, simulador de deducción en el IRPF por ejercicio y certificado anual con todas las donaciones del año y el total. En los datos de demostración, Martín es donante recurrente.
7. **Auditoría**: acciones sensibles con fecha, usuario y registro afectado.

Para la vista móvil, abra las herramientas de desarrollo del navegador y elija un ancho de 320 px.

## Funcionalidades

| Nivel | Funcionalidad | Estado |
|---|---|---|
| Núcleo | Ficha de la entidad con validación de NIF, campos obligatorios y correo | Hecho |
| Núcleo | Alta de donantes con validación de DNI, NIE y CIF, correspondencia con el tipo y control de duplicados | Hecho |
| Núcleo | Registro de donaciones: importe hasta 1.000.000 €, fecha no futura, forma de pago de lista cerrada | Hecho |
| Núcleo | Certificado individual imprimible con el contenido del artículo 24 de la Ley 49/2002 | Hecho |
| Núcleo | Numeración correlativa, reemisión con el mismo número y bloqueo si la entidad no está acogida | Hecho |
| Núcleo | Donación con certificado inmodificable (disparadores SQLite) | Hecho |
| Mejora | Certificado anual por donante y ejercicio | Hecho |
| Mejora | Histórico de donaciones y certificados por donante | Hecho |
| Mejora | Panel de impacto con recaudación por mes | Hecho |
| Mejora | Exportación a PDF | Pendiente: se imprime a PDF desde el navegador |
| Mejora | Donaciones periódicas | Pendiente |
| Desafío | Simulador IRPF: 80 % de los primeros 250 €, 40 % del resto y 45 % para donantes recurrentes, configurable en `appsettings.json` | Hecho |
| Desafío | Exportación para el Modelo 182 | Pendiente |

## Arquitectura

```
src/Donations.Web/
  Domain/     NifValidator, Money, NifMasking, CertificateTexts y tipos de dominio (funciones puras)
  Services/   EntityProfileService, DonorService, DonationService, CertificateService, AuditService
  Data/       Enlace con winsqlite3, sesión con parámetros enlazados, esquema con CHECK, UNIQUE y disparadores
  Security/   Credenciales, bloqueo de cuenta, límite de intentos y cabeceras de seguridad
  Demo/       Modo demostración y carga de datos ficticios
  Pages/      Razor Pages: solo presentación, sin reglas de negocio
  wwwroot/    Hoja de estilos única y un script externo para imprimir
```

- Las páginas solo llaman a servicios. Los servicios devuelven `Result<T>` con errores unidos a cada campo, que la página muestra junto al campo.
- Los importes se guardan en céntimos (`long`), nunca en coma flotante.
- Las reglas críticas se repiten en la base de datos: `UNIQUE` en el NIF y en el número de certificado, `CHECK` en importes y formas de pago, y disparadores que impiden modificar o borrar una donación certificada.
- El número de certificado se asigna dentro de una transacción `BEGIN IMMEDIATE`, así que dos emisiones simultáneas no pueden repetir número.

## Seguridad

- Área `/admin` protegida: sin sesión redirige al inicio de sesión.
- Credenciales del administrador desde variables de entorno o generadas al azar; nunca en el código ni en ficheros versionados. Comparación en tiempo constante.
- Bloqueo de la cuenta durante 15 minutos tras 5 intentos fallidos, y máximo de 10 envíos del formulario de acceso por minuto y dirección IP, con aviso de cuándo reintentar.
- Mismo mensaje para usuario o contraseña incorrectos.
- Cookie de sesión `HttpOnly` y `SameSite=Strict`, con cierre tras 30 minutos de inactividad.
- Token antifalsificación en todos los formularios.
- Cabeceras en todas las respuestas: `Content-Security-Policy` sin excepciones (no hay scripts ni estilos en línea), `X-Content-Type-Options`, `X-Frame-Options` y `Referrer-Policy`. `Cache-Control: no-store` en el área privada.
- Consultas SQL siempre con parámetros enlazados. Salida HTML codificada por Razor.
- Servidor ligado solo a `localhost`.

## Protección de datos

- [x] Enlaces al aviso legal y a la política de privacidad en el pie de todas las páginas.
- [x] Textos legales marcados como borrador orientativo.
- [x] Información básica del tratamiento (responsable, finalidad, base jurídica y derechos) en el formulario de alta.
- [x] Casilla de aceptación sin marcar; sin ella el alta se rechaza con el motivo.
- [x] Se guardan la fecha y hora de aceptación y la versión de la política aceptada.
- [x] Solo se piden los datos necesarios: nombre o razón social, NIF y domicilio fiscal.
- [x] NIF parcialmente oculto en los listados (solo los cuatro últimos caracteres).
- [x] El registro de auditoría no guarda NIF, contraseñas ni datos personales.
- [x] Datos de demostración 100 % ficticios.

## Lista de comprobación de accesibilidad (WCAG 2.1 AA)

- [x] `lang="es"` y título único en cada página.
- [x] Enlace «Saltar al contenido» como primer elemento enfocable.
- [x] Regiones `header`, `nav`, `main` y `footer`; una sola `h1` por página y encabezados sin saltos.
- [x] Todo se usa con teclado; foco visible de 3 px (naranja sobre fondo claro, amarillo sobre fondo oscuro).
- [x] Contraste mínimo de 4,5:1; los pares de color están calculados en la cabecera de `site.css`.
- [x] Cada campo tiene etiqueta visible; los obligatorios lo indican con texto.
- [x] Errores en un resumen con `role="alert"` y junto a cada campo, vinculados con `aria-describedby`.
- [x] Mensajes de resultado en una región `role="status"`, anunciada sin mover el foco.
- [x] Sección actual del menú marcada con `aria-current="page"`.
- [x] Tablas con `caption` y encabezados `th` con `scope`.
- [x] Logotipo decorativo con `aria-hidden`; imágenes informativas con texto alternativo.
- [x] Texto en `rem`, ampliable al 200 % sin pérdida de contenido.
- [x] Animaciones desactivadas con `prefers-reduced-motion` y ningún movimiento continuo.

## Lista de comprobación de diseño responsive

- [x] Diseño mobile-first sin anchos fijos; sin desplazamiento horizontal desde 320 px.
- [x] Controles interactivos de al menos 44 × 44 px.
- [x] Por debajo de 768 px cada fila de las tablas se muestra como un bloque con sus datos etiquetados.
- [x] Vista de tableta y escritorio a partir de 768 px (tarjetas del panel y pasos en columnas).
- [x] Hoja de estilos de impresión para los certificados, sin menús ni pie.

## Desarrollo guiado por especificaciones con Kiro

- **Especificaciones** en `.kiro/specs/donation-management-system/`: `requirements.md` (12 requisitos en formato EARS), `design.md` y `tasks.md`.
- **Steering** en `.kiro/steering/`: convenciones, estructura, seguridad y privacidad, y accesibilidad y responsive.
- **Hooks** en `.kiro/hooks/` y **subagentes** en `.kiro/agents/`.
- Cada commit cita los requisitos que cubre, por ejemplo `feat: ... (Req 6.4, 11.1)`.
- **Trazabilidad**: [docs/trazabilidad.md](docs/trazabilidad.md) relaciona cada criterio de aceptación con el código que lo cumple.

## Diferencias con el diseño y limitaciones conocidas

El prototipo se construyó en el tiempo del reto sobre un equipo sin el SDK de .NET 10 y sin acceso a NuGet. Por eso se aparta de `design.md` en estos puntos, que quedan como trabajo pendiente:

- **.NET 9** en lugar de .NET 10. Basta con cambiar `<TargetFramework>` en `Donations.Web.csproj`.
- **SQLite de Windows con consultas parametrizadas** en lugar de EF Core, y **un único administrador** en lugar de ASP.NET Core Identity con roles.
- **Alta de donantes por la entidad**: no están el autorregistro, la verificación por correo ni el área del donante (requisitos 2.1, 3 y 6.7 del diseño).
- **Sin estados de donación** (pendiente, confirmada, rechazada): las donaciones que registra la entidad se consideran recibidas.
- **Contraseña del administrador** comparada en memoria, sin scrypt (requisito 6.3).
- **Sin proyecto de pruebas automatizadas**: el flujo se ha comprobado con peticiones HTTP reales (acceso, validaciones, numeración, idempotencia, bloqueo, cabeceras y token antifalsificación).
- Los textos legales y las menciones del certificado son borradores y deben revisarse con una asesoría fiscal.
