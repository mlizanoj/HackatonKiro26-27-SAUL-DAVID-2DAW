# Trazabilidad entre requisitos y código

Relación entre los criterios de aceptación de `.kiro/specs/donation-management-system/requirements.md` y el código del prototipo. Las rutas son relativas a `src/Donations.Web/`.

Estados: **Hecho**, **Parcial** (cubierto con una simplificación indicada) y **Pendiente**.

## Núcleo obligatorio

| Requisito | Estado | Dónde se cumple |
|---|---|---|
| 1.1 Ficha única de la entidad | Hecho | `Data/Schema.cs` (`CHECK (Id = 1)`), `Services/EntityProfileService.cs`, `Pages/Admin/Ficha.cshtml` |
| 1.2 NIF de la entidad válido | Hecho | `Domain/NifValidator.cs`, `EntityProfileService.Validate` |
| 1.3 Campos obligatorios y correo válido | Hecho | `EntityProfileService.Validate` |
| 1.4 Datos de la entidad en la portada | Hecho | `Pages/Index.cshtml` |
| 2.1, 2.2 Alta de donante individual y jurídico | Parcial | `Services/DonorService.cs`, `Pages/Admin/Donantes/Nuevo.cshtml`. La entidad da de alta al donante; no hay autorregistro con cuenta |
| 2.3 NIF con carácter de control | Hecho | `NifValidator.Classify` |
| 2.4 NIF acorde al tipo de donante | Hecho | `DonorService.ValidateNif` |
| 2.5 NIF duplicado | Hecho | `UNIQUE` en `Donors.Nif`, traducido en `DonorService.Create` |
| 2.6 a 2.10, 3.x Cuentas de donante y verificación por correo | Pendiente | No hay área de donante en el prototipo |
| 4.2 Importe > 0, dos decimales, máximo 1.000.000 € | Hecho | `Domain/Money.cs`, `CHECK` en `Donations.AmountCents` |
| 4.3 Fecha no futura | Hecho | `DonationService.Validate` con `TimeProvider` |
| 4.4 Formas de pago cerradas | Hecho | `Domain/PaymentMethod.cs`, `CHECK` en `Donations.PaymentMethod` |
| 4.8 Donación registrada por la entidad | Hecho | `DonationService.Register`, `Pages/Admin/Donaciones/Nueva.cshtml` |
| 4.1, 4.5 a 4.7, 4.9 Estados de la donación | Pendiente | Las donaciones registradas por la entidad se consideran recibidas |
| 4.10 Donación certificada inmodificable | Hecho | Disparadores `DonationLockedByCertificate*` en `Data/Schema.cs` |
| 4.11 Listados por fecha descendente | Hecho | `DonationService.List` y `ListByDonor` |
| 5.1 Certificado imprimible | Hecho | `Pages/Admin/Donaciones/Certificado.cshtml`, `@media print` en `wwwroot/css/site.css` |
| 5.3 Sin Ley 49/2002 no hay certificado | Hecho | `CertificateService.CheckProfile` |
| 5.4 a 5.8 Contenido del artículo 24 | Hecho | `Domain/CertificateDocument.cs`, `Domain/CertificateTexts.cs`, destino en la ficha (`Purpose`) |
| 5.9 Número correlativo único | Hecho | `CertificateService.TryIssue` en transacción `BEGIN IMMEDIATE`, `UNIQUE` en `Certificates.Number` |
| 5.10 Reemisión con el mismo número | Hecho | `CertificateService.IssueOrGet` |
| 5.11 Leyenda de demostración | Hecho | `Demo/DemoMode.cs`, vistas de certificado |
| 6.1, 6.2 Acceso con sesión | Parcial | `AuthorizeFolder("/Admin")` en `Program.cs`. Usuario en lugar de correo |
| 6.3 scrypt | Pendiente | Credencial única desde variables de entorno, comparada en tiempo constante (`Security/AdminCredentials.cs`) |
| 6.4 Bloqueo tras 5 intentos durante 15 minutos | Hecho | `Security/LoginLockout.cs` |
| 6.5 Mensaje de error único | Hecho | `Pages/Cuenta/Acceder.cshtml.cs` |
| 6.9 Cierre por 30 minutos de inactividad | Hecho | `ExpireTimeSpan` y `SlidingExpiration` en `Program.cs` |
| 6.10 Token antifalsificación | Hecho | Razor Pages en todos los formularios `POST` |
| 6.11, 6.12 Cabeceras y `no-store` | Hecho | `Security/SecurityHeadersMiddleware.cs` |
| 6.13 Cookie `HttpOnly` y `SameSite` | Hecho | `AddCookie` en `Program.cs` |
| 6.14 Secretos fuera del código | Hecho | `AdminCredentials.FromConfiguration`, `.gitignore` |
| 6.15 10 intentos por minuto e IP | Hecho | `Security/LoginRateLimit.cs` |
| 6.16 Salida escapada | Hecho | Codificación de Razor; sin `Html.Raw` |
| 6.17, 6.18 Auditoría sin datos personales | Hecho | `Services/AuditService.cs`, `Pages/Admin/Auditoria.cshtml` |
| 7.1, 7.7 Enlaces legales y borrador | Hecho | `Pages/Shared/_Layout.cshtml`, `Pages/AvisoLegal.cshtml`, `Pages/PoliticaPrivacidad.cshtml` |
| 7.2 Información básica del tratamiento | Hecho | `Pages/Shared/_PrivacyNotice.cshtml` |
| 7.3, 7.4 Casilla sin marcar y obligatoria | Hecho | `Nuevo.cshtml`, `DonorService.Validate` |
| 7.5 Fecha y versión de la política | Hecho | `Donors.PrivacyAcceptedAtUtc`, `Donors.PolicyVersion` |
| 7.6 Solo datos necesarios | Hecho | `Domain/Donor.cs` |
| 7.9 NIF enmascarado en listados | Hecho | `Domain/NifMasking.cs` |
| 8.1 a 8.9 Accesibilidad | Hecho | `_Layout.cshtml`, formularios, `site.css`. Ver la lista de comprobación del README |
| 9.1 a 9.3 Responsive | Hecho | `site.css` (mobile-first, 44 px, tablas apiladas por debajo de 768 px) |
| 10.1 SQLite local | Hecho | `Data/Database.cs`, `data/donations.db` |
| 10.2 a 10.4 Localhost sin servicios externos | Hecho | `Kestrel` en `appsettings.json`, sin dependencias de NuGet |
| 10.5, 10.6 Datos de demostración ficticios | Hecho | `Demo/DemoSeeder.cs` |

## Mejoras y desafío

| Requisito | Estado | Dónde se cumple |
|---|---|---|
| 11.1 Certificado anual | Hecho | `CertificateService.GetAnnual`, `Pages/Admin/Donantes/CertificadoAnual.cshtml` |
| 11.2 PDF | Pendiente | Se puede imprimir a PDF desde el navegador |
| 11.3 Donaciones periódicas | Pendiente | |
| 11.4 Histórico por donante | Hecho | `DonationService.ListByDonor`, `Pages/Admin/Donantes/Detalle.cshtml` |
| 11.5 Cuadro de mando | Hecho | `DonationService.GetSummary`, `Pages/Admin/Index.cshtml` |
| 12.1 a 12.3 Simulador IRPF | Hecho | `Domain/IrpfSimulator.cs`, `Domain/IrpfOptions.cs`, sección `Irpf` de `appsettings.json` |
| 12.4 Modelo 182 | Pendiente | |
