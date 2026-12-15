---
inclusion: always
---

# Estructura del proyecto

Esta es la disposición de carpetas que crea la tarea 1.1 de `tasks.md`. Los permisos de escritura de los subagentes de `.kiro/agents/` dependen de ella: si se cambia, se actualizan también esas reglas.

```
.kiro/
  specs/donation-management-system/   requirements.md, design.md, tasks.md
  steering/                           reglas de proyecto
  hooks/                              automatizaciones
  agents/                             subagentes especializados
src/Donations.Web/                    único proyecto de producción (Razor Pages, .NET)
  Pages/                              .cshtml y .cshtml.cs (solo presentación, sin reglas de negocio)
  Pages/Shared/                       layout, parciales
  wwwroot/                            css, imágenes, js mínimo
  Domain/                             entidades, NifValidator, Money, CertificateTexts
  Services/                           IDonorService, IDonationService, ICertificateService, IAuditService...
  Data/                               DbContext, migraciones EF Core, disparadores SQLite
  Security/                           Identity, cabeceras, cookies, bloqueo
  Demo/                               carga de datos ficticios
  Program.cs
tests/Donations.Tests/                xUnit, FsCheck.Xunit, Mvc.Testing
data/                                 base de datos SQLite local (ignorada por git) y datos de demostración
docs/                                 documentación, trazabilidad, guion del pitch
Readme.md
```

## Reparto por capas
| Capa | Carpetas | Agente |
|---|---|---|
| Interfaz | `src/Donations.Web/Pages/**`, `src/Donations.Web/wwwroot/**` | `frontend-ui` |
| Dominio, datos y seguridad | `Domain/`, `Services/`, `Data/`, `Security/`, `Demo/`, `Program.cs`, `*.csproj`, `appsettings.json` | `backend-domain` |
| Pruebas unitarias y de integración | `tests/**` | `test-runner` |
| Pruebas de navegador (axe, 320 px, teclado) | `tests/e2e/**` | `a11y-e2e-tester` |
| Fallos que cruzan capas | `src/Donations.Web/**`, `tests/**` | `debugger` |
| Datos de demostración y scripts | `data/demo/**`, `scripts/**` | `demo-data-curator` |
| Especificación | `.kiro/specs/**` | `spec-keeper` |
| Documentación | `**/*.md`, `docs/**` (no `.kiro/**`) | `docs-writer` |
| Pitch y guion de la demo | `docs/pitch/**` | `pitch-coach` |
| Revisión de código y seguridad | solo lectura | `code-reviewer` |
| Cumplimiento fiscal y legal | solo lectura y web oficial | `fiscal-compliance-checker` |
| Comprobación de la entrega | solo lectura y consultas git | `delivery-checker` |

Las páginas de `Pages/` llaman a las interfaces de `Services/`. Si una página necesita un servicio que no existe, `frontend-ui` lo pide a `backend-domain` y no lo crea.
