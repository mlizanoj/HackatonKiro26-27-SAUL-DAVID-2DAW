---
inclusion: always
---

# Convenciones del proyecto

## Idioma
- Toda la interfaz, los mensajes de error, los textos legales, el README y los comentarios de documentación están en **español de España** (`lang="es"`).
- Los identificadores de código (clases, métodos, variables) están en **inglés**, como en `design.md`. Los términos del dominio fiscal que no tienen traducción exacta se mantienen en español en los textos y en inglés en el código (`Donor`, `Donation`, `Certificate`).
- Importes en pantalla con formato español: `1.234,50 €`. Fechas `dd/MM/yyyy`.

## Método de trabajo (spec driven)
- La fuente de verdad está en `.kiro/specs/donation-management-system/` (`requirements.md`, `design.md`, `tasks.md`).
- Cada cambio de código corresponde a una tarea de `tasks.md`. Si un cambio no encaja en ninguna tarea, se actualiza primero la spec.
- Al terminar una tarea se marca en `tasks.md` y se cita el requisito que cubre en el mensaje de commit (por ejemplo `feat: alta de donantes (Req 2.1, 2.3)`).
- Las pruebas llevan en su nombre o comentario el requisito o la propiedad que validan (`Property 4`, `Req 4.7`).

## Stack y arquitectura
- C# sobre .NET (versión fijada en `design.md`), Razor Pages, EF Core con SQLite, ASP.NET Core Identity.
- Las páginas no contienen reglas de negocio: llaman a servicios de dominio. Los validadores (`NifValidator`, `Money`) son funciones puras.
- Importes siempre en céntimos (`long`). Nunca `double` ni `float` para dinero.
- Las restricciones críticas se repiten en SQLite (`UNIQUE`, `CHECK`, disparadores).

## Estilo de código
- Un tipo por fichero. Nombres de fichero igual al tipo.
- `nullable` activado, `TreatWarningsAsErrors` en el proyecto de producción.
- Sin SQL concatenado con datos del usuario. Solo EF Core con parámetros.
- Métodos cortos, con una sola responsabilidad. Sin código muerto ni comentarios que repitan el código.

## Datos y secretos
- Ningún secreto, contraseña ni clave en el código ni en ficheros versionados. Credenciales por variables de entorno (`DONATIONS_ADMIN_USER`, `DONATIONS_ADMIN_PASSWORD`).
- Datos de demostración 100 % ficticios. NIF generados con letra de control válida pero sin correspondencia con personas reales.
- Los ficheros `*.db`, `*.db-shm`, `*.db-wal` y `appsettings.Local.json` están en `.gitignore`.

## Git
- Commits pequeños y en español, con prefijo convencional (`feat`, `fix`, `test`, `docs`, `chore`).
- No reescribir historial publicado.
