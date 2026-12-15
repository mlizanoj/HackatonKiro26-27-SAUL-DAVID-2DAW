---
inclusion: always
---

# Seguridad y protección de datos (RGPD, LOPDGDD, LSSI)

## Datos personales
- Se recogen solo los datos necesarios: nombre o razón social, NIF y domicilio fiscal. No se pide correo ni teléfono.
- El NIF completo no aparece en logs, auditoría, mensajes de error ni URLs. Si hay que mostrarlo en un listado, se enmascara (últimos 4 caracteres).
- Los registros de log no incluyen nombres, NIF ni contraseñas.

## Consentimiento e información
- Enlaces a **Aviso Legal** y **Política de Privacidad** en el pie de todas las páginas.
- Todo formulario con datos personales muestra información básica por capas: responsable, finalidad, base jurídica, derechos y enlace a la política.
- Casilla de aceptación **sin marcar** por defecto. Se guarda la fecha y hora de aceptación.
- Los textos legales son borradores orientativos y así se indica en la propia página.

## Seguridad de la aplicación
- Todas las páginas de gestión exigen sesión. Por defecto, una página nueva está protegida salvo que se declare pública.
- Token antifalsificación en cada formulario POST.
- Cabeceras `Content-Security-Policy`, `X-Content-Type-Options` y `X-Frame-Options` en todas las respuestas. Sin JavaScript ni estilos en línea, para no abrir excepciones en la CSP.
- Cookies `HttpOnly`, `Secure`, `SameSite=Strict`. Sesión de 30 minutos de inactividad.
- Mensajes de inicio de sesión genéricos (no revelar si la cuenta existe).
- Consultas solo con EF Core parametrizado. Validación en servidor siempre, aunque el cliente también valide.
- Salida codificada por Razor. Nunca `Html.Raw` con datos del usuario.

## Secretos
- Nada de contraseñas, claves ni cadenas de conexión con secretos en el repositorio.
- Credenciales iniciales por variables de entorno. Si faltan, la aplicación no crea el usuario y lo indica.
- No incluir `.env`, bases de datos ni `appsettings.Local.json` en commits.

## Dependencias
- Solo librerías de código abierto o con licencia compatible con una ONG. Cada dependencia nueva se justifica en `design.md`.
- Se fijan las versiones y se evita añadir paquetes para tareas que el framework ya resuelve.
