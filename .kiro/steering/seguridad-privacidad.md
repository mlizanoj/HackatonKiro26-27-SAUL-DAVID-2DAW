---
inclusion: always
---

# Seguridad y protección de datos (RGPD, LOPDGDD, LSSI)

## Datos personales
- Se recogen solo los datos necesarios: nombre o razón social, NIF, domicilio fiscal y correo electrónico. El correo es imprescindible para la Cuenta y la verificación (Req 2.1, 2.2). No se pide teléfono.
- El NIF completo y los tokens de verificación no aparecen en logs, auditoría, mensajes de error ni URLs (Req 3.2, 6.18). Si hay que mostrar el NIF en un listado, se enmascara (últimos 4 caracteres).
- Los registros de log y de auditoría no incluyen nombres, NIF completos, tokens ni contraseñas.

## Consentimiento e información
- Enlaces a **Aviso Legal** y **Política de Privacidad** en el pie de todas las páginas.
- Todo formulario con datos personales muestra información básica por capas: responsable, finalidad, base jurídica, derechos y enlace a la política.
- Casilla de aceptación **sin marcar** por defecto. Se guarda la fecha y hora de aceptación.
- Los textos legales son borradores orientativos y así se indica en la propia página.

## Seguridad de la aplicación
- Todas las páginas de gestión exigen sesión. Por defecto, una página nueva está protegida salvo que se declare pública.
- Token antifalsificación en cada formulario POST (Req 6.10).
- Cabeceras `Content-Security-Policy`, `X-Content-Type-Options`, `X-Frame-Options` y `Referrer-Policy` en todas las respuestas (Req 6.11). `Cache-Control: no-store` en las páginas privadas (Req 6.12). Sin JavaScript ni estilos en línea, para no abrir excepciones en la CSP.
- Cookies `HttpOnly`, `SameSite` y, salvo en desarrollo local por HTTP, `Secure` (Req 6.13). Sesión de 30 minutos de inactividad y regeneración del identificador de sesión al iniciar sesión (Req 6.6, 6.9).
- Contraseñas con scrypt (N=2^17, r=8, p=1) y sal aleatoria por Cuenta (Req 6.3). Nunca en claro ni con otro algoritmo.
- Los tokens de verificación se guardan solo como resumen; nunca el token en claro (Req 3.2, 6.18).
- Mensajes de inicio de sesión genéricos (no revelar si la cuenta existe).
- Consultas solo con EF Core parametrizado. Validación en servidor siempre, aunque el cliente también valide.
- Salida codificada por Razor. Nunca `Html.Raw` con datos del usuario (Req 6.16).

## Secretos
- Nada de contraseñas, claves ni cadenas de conexión con secretos en el repositorio.
- Credenciales iniciales por variables de entorno. Si faltan, la aplicación no crea el usuario y lo indica.
- No incluir `.env`, bases de datos ni `appsettings.Local.json` en commits.

## Dependencias
- Solo librerías de código abierto o con licencia compatible con una ONG. Cada dependencia nueva se justifica en `design.md`.
- Se fijan las versiones y se evita añadir paquetes para tareas que el framework ya resuelve.
