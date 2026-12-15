# Design Document

## Overview
Plataforma web local para que una ONG gestione su Ficha de la Entidad, reciba el alta automática de Donantes, registre Donaciones en dinero y emita Certificados de Donación válidos para la deducción en el IRPF según la Ley 49/2002.

A diferencia del borrador anterior, el alta de Donantes es de autoservicio: cada persona crea su propia Cuenta con correo electrónico y contraseña, el Sistema verifica su correo con un Enlace de verificación de un solo uso y solo entonces puede declarar Donaciones y obtener Certificados. Las Donaciones tienen un ciclo de vida (Pendiente, Confirmada, Rechazada) y únicamente se certifican las Confirmadas. Para la demo no se usan servicios externos: los correos se entregan en un Buzón de demostración y los pagos se simulan en Modo demostración.

La aplicación se construye en C# sobre ASP.NET Core en .NET 10 (LTS), con Razor Pages renderizadas en servidor, base de datos SQLite mediante EF Core y autenticación con ASP.NET Core Identity. Se ejecuta en localhost, escucha solo en la interfaz local y no depende de servicios cloud. El núcleo obligatorio cubre los requisitos 1 a 10. Las mejoras (11) y el desafío (12) se diseñan como funciones opcionales, activadas por configuración, que solo se abordan cuando el núcleo funciona.

## Key Decisions

| # | Decisión | Elección | Motivo | Alternativa descartada |
|---|---|---|---|---|
| 1 | Lenguaje y runtime | C# sobre .NET 10 LTS | Tipado estático, codificación de salida y protección CSRF del framework, Identity con hash y bloqueo de cuenta, limitador de peticiones integrado, y pocas dependencias de terceros | TypeScript con Node: cada paquete npm añade superficie de ataque. Python no está instalado |
| 2 | Versión del SDK | Instalar el SDK de .NET 10 antes de empezar | El equipo solo tiene instalado el SDK 9.0.318, que ya no recibe parches de seguridad | Usar .NET 9: sin parches de seguridad |
| 3 | Interfaz | Razor Pages renderizado en servidor, sin JavaScript ni estilos en línea | HTML accesible por defecto, formularios con token antifalsificación y CSP sin excepciones | SPA con API REST: más código y más superficie de autenticación |
| 4 | Persistencia | SQLite con EF Core | Lo exige el reto (localhost, sin cloud). EF Core parametriza las consultas y gestiona las migraciones | PostgreSQL: requiere servidor propio |
| 5 | Importes | Enteros en céntimos (`long`) | Evita errores de coma flotante y permite sumar totales exactos en SQL | `decimal` guardado como texto en SQLite, que no ordena ni suma de forma nativa |
| 6 | Fecha y hora | `DateTime` en UTC guardado como texto ISO-8601 | SQLite con EF Core no ordena ni compara `DateTimeOffset` en SQL; se convierte a UTC al guardar y a hora local en la vista | `DateTimeOffset`: la ordenación se evaluaría en cliente |
| 7 | Autenticación y roles | ASP.NET Core Identity con dos roles, Administrador y Donante, y cookie de sesión | Hash de contraseñas con sal, bloqueo por intentos, regeneración de identificador de sesión y gestión de roles incluidos | JWT: innecesario en páginas renderizadas |
| 8 | Hash de contraseñas | scrypt (N=2^17, r=8, p=1) mediante un `IPasswordHasher<ApplicationUser>` propio apoyado en BouncyCastle.Cryptography | El requisito 6.3 exige scrypt con esos parámetros; la BCL de .NET no trae scrypt. BouncyCastle es código abierto y gestionado puro, sin dependencias nativas | NSec.Cryptography: también vale y es más rápida, pero requiere libsodium nativo y el Redistribuible de Visual C++ en Windows, un riesgo en una demo |
| 9 | Coste del hash | `SemaphoreSlim` que limita los hashes de scrypt concurrentes | N=2^17, r=8 consume unos 128 MiB por hash; sin límite, varios inicios de sesión simultáneos agotarían la memoria | Sin límite: riesgo de denegación de servicio por memoria |
| 10 | Límite de peticiones | Limitador integrado de ASP.NET Core (`Microsoft.AspNetCore.RateLimiting`), con partición por Dirección de origen | Cubre 2.8, 3.8 y 6.15 sin librerías externas; devuelve la cabecera con el tiempo de reintento | Contador propio en base de datos: más código y menos robusto |
| 11 | Correo electrónico | Buzón de demostración: los mensajes se guardan y se muestran en una página local, sin SMTP | El requisito 10.2 prohíbe servicios externos de correo. El Enlace de verificación se lee del Buzón | SMTP real: incumple el reto y añade secretos |
| 12 | Modo demostración | Marca de configuración (`Demo:Enabled`) | Activa el Buzón de demostración y el Pago simulado, y añade la leyenda del certificado. Fuera de demo, el Buzón no se expone | Dos compilaciones distintas: más mantenimiento |
| 13 | Verificación de identidad | Validez formal del NIF, confirmación del correo y VIES opcional | Son las comprobaciones gratuitas disponibles. Ninguna prueba que el nombre corresponda al NIF; esa consulta solo la ofrece la AEAT con certificado | Consulta de titularidad en la AEAT: requiere certificado electrónico, fuera del alcance |
| 14 | VIES | Cliente HTTP opcional, desactivado por defecto, con tiempo de espera de 5 segundos y resultado Confirmado, No consta o No disponible | El requisito 3.11 a 3.13 lo pide como información adicional, sin condicionar el registro | Consulta obligatoria: bloquearía el registro si VIES no responde |
| 15 | Certificado imprimible | HTML con hoja de estilos `@media print` en el núcleo | Se imprime desde el navegador sin dependencias | — |
| 16 | PDF (mejora) | QuestPDF con su licencia Community (MIT) | Gratuita para ONG y entidades sin ánimo de lucro. Genera un PDF propio | Impresión del navegador sin librería: no entrega un fichero PDF |
| 17 | Escucha de red | Kestrel ligado a `https://localhost` y `http://localhost` (127.0.0.1) | El requisito 10.3 exige escuchar solo en la interfaz local | Escuchar en `0.0.0.0`: expondría la aplicación en la red |
| 18 | Datos de demostración | Comando `dotnet run --project src/Donations.Web -- seed-demo` | El requisito 10.5 pide un comando que cree Administrador, Donantes Verificados y Donaciones Confirmadas, y muestre contraseñas aleatorias una vez | Datos insertados en cada arranque: ensucia la base de datos de producción |
| 19 | Pruebas | xUnit, FsCheck.Xunit para propiedades y Microsoft.AspNetCore.Mvc.Testing para integración | FsCheck genera 100 casos por propiedad y se integra con `[Property]` | Pruebas solo con ejemplos: no cubren datos generados |

## Architecture

```mermaid
graph TD
    U["Navegador en localhost"] -->|HTTPS 127.0.0.1| MW["Middleware: HTTPS, cabeceras, RateLimiter, Identity, Antiforgery"]
    MW --> R["Razor Pages"]
    R --> P["Páginas públicas: inicio, Aviso Legal, Política de Privacidad, registro, verificación, acceso"]
    R --> DA["Área de Donante con sesión"]
    R --> AA["Área de administración con sesión"]
    P --> S["Servicios de dominio"]
    DA --> S
    AA --> S
    S --> V["NifValidator y Money (puros)"]
    S --> VER["VerificationService"]
    S --> CERT["CertificateService"]
    S --> AU["AuditService"]
    S --> MBX["DemoMailbox (Modo demostración)"]
    S --> VIES["ViesClient (opcional)"]
    S --> E["EF Core"]
    CERT --> Q["QuestPDF (mejora)"]
    E --> D[("SQLite local en data/")]
    I["ASP.NET Core Identity + scrypt hasher"] --> D
```

Reglas de la arquitectura:
- Las páginas no contienen reglas de negocio. Solo llaman a los servicios y muestran el resultado.
- `NifValidator` y `Money` son funciones puras sin acceso a base de datos. Así se prueban con propiedades.
- El tiempo se inyecta con `TimeProvider`, de modo que la caducidad de los Enlaces de verificación y las fechas de Donación se pueden probar con un reloj fijo.
- Las restricciones críticas se repiten en la base de datos (claves únicas, `CHECK` y disparadores), de modo que una escritura directa tampoco puede saltarse las reglas.

## Components and Interfaces

### Validación pura

```csharp
public enum NifKind { Dni, Nie, Cif, Invalid }

public static class NifValidator
{
    // Acepta DNI, NIE y CIF. Normaliza mayúsculas, espacios y guiones antes de validar.
    public static NifValidationResult Validate(string? raw);

    // Para 2.4: indica el tipo de NIF detectado tras validar.
    public static NifKind Classify(string? raw);
}

public sealed record NifValidationResult(bool IsValid, NifKind Kind, string? ErrorMessage);

public static class Money
{
    // "12,50" o "12.50" -> 1250. Rechaza <= 0, más de dos decimales y > 100000000 (1.000.000 €).
    public static bool TryParse(string? input, out long cents);

    // 1250 -> "12,50". El símbolo del euro se añade solo en la vista.
    public static string Format(long cents);

    public const long MaxCents = 100_000_000; // 1.000.000,00 €
}

public static class NifMasking
{
    // Para 7.9: conserva la longitud y muestra solo los 4 últimos caracteres.
    public static string Mask(string nif);
}
```

Reglas de `NifValidator`:
- DNI: ocho dígitos seguidos de una letra. La letra es `TRWAGMYFPDXBNJZSQVHLCKE[n % 23]`, donde `n` son los ocho dígitos.
- NIE: prefijo X, Y o Z, siete dígitos y una letra. El prefijo se sustituye por 0, 1 o 2 y se aplica la regla del DNI.
- CIF: letra inicial válida, siete dígitos y carácter de control, según el algoritmo oficial, probado con CIF de referencia.
- `Classify` devuelve `Dni` o `Nie` (válidos para un Donante Individual) o `Cif` (válido para un Donante Jurídico). El registro (2.4) acepta el NIF solo si el tipo detectado corresponde al tipo de Donante elegido.

### Resultado y errores

```csharp
public sealed record FieldError(string Field, string Message);

// Los errores van unidos al campo para mostrarlos junto a él (8.7).
public sealed record Result<T>(T? Value, IReadOnlyList<FieldError> Errors)
{
    public bool IsSuccess => Errors.Count == 0;
    public static Result<T> Ok(T value) => new(value, []);
    public static Result<T> Fail(params FieldError[] errors) => new(default, errors);
}
```

### Servicios de dominio

```csharp
public interface IEntityProfileService
{
    Task<Result<EntityProfile>> SaveAsync(EntityProfileInput input, CancellationToken ct);  // 1.1, 1.2, 1.3
    Task<EntityProfile?> GetAsync(CancellationToken ct);                                      // 1.4, 5.3, 5.4
}

public interface IDonorRegistrationService
{
    // 2.1-2.7, 7.3-7.5: crea Cuenta (rol Donante) y Donante en estado Pendiente, guarda la
    // aceptación de la Política y su versión, y lanza la verificación del correo.
    Task<Result<Donor>> RegisterAsync(DonorRegistrationInput input, CancellationToken ct);
}

public interface IDonorService
{
    Task<Result<Donor>> UpdateFiscalAddressAsync(int donorId, string fiscalAddress, CancellationToken ct); // 2.9, 2.10
    Task<Donor?> GetAsync(int donorId, CancellationToken ct);
    Task<IReadOnlyList<Donor>> ListAsync(CancellationToken ct);
    Task<DonorExport?> ExportAsync(int donorId, CancellationToken ct);      // 7.10 (opcional)
    Task<Result<bool>> EraseOrDeactivateAsync(int donorId, CancellationToken ct); // 7.11, 7.12 (opcional)
    Task<Result<bool>> AnonymizeAsync(int donorId, CancellationToken ct);   // mejora de enmascarado/anonimización
}

public interface IVerificationService
{
    Task IssueAsync(int donorId, CancellationToken ct);                     // 3.1, 3.7
    Task<VerificationView?> PeekAsync(string rawToken, CancellationToken ct);   // 3.4 GET, no cambia estado
    Task<Result<bool>> ConfirmAsync(string rawToken, CancellationToken ct);     // 3.5 POST, confirma e invalida
    Task<Result<bool>> ResendAsync(int donorId, CancellationToken ct);      // 3.7, 3.8
}

public interface IDonationService
{
    Task<Result<Donation>> DeclareAsync(int donorId, DonationInput input, CancellationToken ct); // 4.1, 4.2, 4.3, 4.4, 4.9, 3.14
    Task<Result<Donation>> RegisterByAdminAsync(int donorId, DonationInput input, CancellationToken ct); // 4.8
    Task<Result<Donation>> ConfirmAsync(int donationId, string adminUser, CancellationToken ct);  // 4.5, 4.7
    Task<Result<Donation>> RejectAsync(int donationId, string adminUser, CancellationToken ct);   // 4.6, 4.7
    Task<Result<Donation>> UpdateAsync(int donationId, DonationInput input, CancellationToken ct); // 4.10 (bloqueo)
    Task<IReadOnlyList<Donation>> ListAsync(DonationQuery query, CancellationToken ct);            // 4.11, 6.7
}

public interface ICertificateService
{
    // 5.1-5.3: solo Donación Confirmada de Donante Verificado y Entidad acogida a la Ley 49/2002.
    // 5.9-5.10: idempotente; si ya existe, devuelve el mismo Número de certificado.
    Task<Result<CertificateDocument>> IssueOrGetAsync(int donationId, AccessContext access, CancellationToken ct);
    Task<Result<AnnualCertificate>> GetAnnualAsync(int donorId, int year, CancellationToken ct);  // 11.1 (opcional)
}

public interface IAuditService
{
    // 6.17: registra la acción sin NIF completo, tokens ni contraseñas (6.18).
    Task RecordAsync(string userName, AuditAction action, int? recordId, string? detail, CancellationToken ct);
}

public interface IDemoMailbox   // activo solo en Modo demostración (3.9, 3.10)
{
    Task DeliverAsync(string to, string subject, string body, CancellationToken ct);
    Task<IReadOnlyList<DemoMessage>> ListAsync(CancellationToken ct);
}

public interface IViesClient    // opcional (3.11-3.13, 7.8)
{
    Task<ViesResult> CheckAsync(string cif, CancellationToken ct); // Confirmado | NoConsta | NoDisponible
}
```

Reglas de `IVerificationService` (Enlace de verificación, 3.1 a 3.8):
1. `IssueAsync` genera un token aleatorio de 256 bits, guarda **solo** su resumen SHA-256 (3.2), fija la caducidad en la hora actual más 24 horas (3.3) e invalida los enlaces anteriores del Donante (3.7). En Modo demostración entrega el enlace en el Buzón; fuera de demo, también (no hay SMTP), y así consta en las Notas.
2. `PeekAsync` localiza el enlace por el resumen del token. Si está vigente, muestra la página de confirmación **sin** cambiar el Estado de verificación (3.4).
3. `ConfirmAsync` marca el Donante como Verificado y el enlace como usado, dentro de una transacción (3.5). Un token caducado, ya usado o inexistente devuelve el mismo error que ofrece solicitar uno nuevo, sin distinguir el caso (3.6).

Reglas de `IDonationService` (ciclo de vida de la Donación):
- `DeclareAsync` exige Donante Verificado (3.14). Valida importe con `Money.TryParse` (4.2), fecha no futura con `TimeProvider` (4.3) y Forma de pago contra la lista cerrada (4.4). Fuera de demo la guarda Pendiente (4.1); en demo la guarda Confirmada y marcada como Pago simulado (4.9).
- `RegisterByAdminAsync` guarda la Donación como Confirmada (4.8).
- `ConfirmAsync` y `RejectAsync` solo actúan sobre una Donación Pendiente; en otro Estado devuelven error (4.7) y registran quién y cuándo (4.5, 4.6).
- `UpdateAsync` rechaza cualquier cambio si la Donación tiene Certificado emitido (4.10); la base de datos lo refuerza con disparadores.

Reglas de `ICertificateService.IssueOrGetAsync`:
1. Si la Donación no está Confirmada o su Donante no está Verificado, devuelve error con el motivo (5.2).
2. Si la Entidad no está acogida a la Ley 49/2002, devuelve error con el motivo (5.3).
3. Si la Donación ya tiene Certificado, devuelve ese Certificado con su Número original (5.10).
4. Si no, en una transacción inserta el Certificado con el siguiente Número correlativo; la restricción `UNIQUE` sobre `Number` impide duplicados (5.9).
5. `AccessContext` aplica el control de acceso: el Donante solo obtiene el Certificado de sus propias Donaciones; en otro caso responde como si no existiera (6.7).

### Textos del certificado

```csharp
public static class CertificateTexts
{
    // Borradores orientativos; revisar con asesoría fiscal y el artículo 24 de la Ley 49/2002.
    public const string Mecenazgo = "La entidad está incluida entre las entidades beneficiarias del mecenazgo reguladas en la Ley 49/2002.";
    public const string Irrevocable = "Esta donación tiene carácter irrevocable, sin perjuicio de las normas imperativas civiles que regulan la revocación de donaciones.";
    public const string DemoLegend = "Datos ficticios de demostración, sin validez fiscal.";
}
```

El texto del **destino** de la Donación (5.7) no es fijo: procede del campo `PurposeStatement` de la Ficha de la Entidad, que describe el fin al que la Entidad destina las donaciones. Así cada ONG redacta su propio destino y el certificado lo reproduce.

### Páginas y rutas

| Ruta | Acceso | Requisitos |
|---|---|---|
| `/` | Público: denominación, misión, correo y mención de la Ley 49/2002 | 1.4, 7.1 |
| `/aviso-legal`, `/politica-privacidad` | Público, marcadas como borrador | 7.1, 7.7 |
| `/cuenta/registro` | Público: alta de Donante Individual o Jurídico | 2.1-2.8, 7.2-7.5 |
| `/cuenta/verificar` | Público: GET muestra confirmación, POST confirma | 3.4, 3.5, 3.6 |
| `/cuenta/reenviar-verificacion` | Donante Pendiente | 3.7, 3.8 |
| `/cuenta/acceder`, `/cuenta/salir` | Público / con sesión | 6.1, 6.2, 6.5 |
| `/demo/buzon` | Solo en Modo demostración | 3.9, 3.10 |
| `/donante` | Donante: sus Donaciones y Certificados | 4.1, 4.11, 5.1 |
| `/donante/donaciones/nueva` | Donante Verificado | 4.1-4.4, 4.9 |
| `/donante/donaciones/{id}/certificado` | Donante titular: imprimible | 5.1-5.11, 6.7 |
| `/donante/perfil` | Donante: domicilio, datos propios, exportación | 2.9, 2.10, 7.10 |
| `/admin/ficha` | Administrador | 1.1-1.3 |
| `/admin/donantes`, `/admin/donantes/{id}` | Administrador | 2.x, 7.9 |
| `/admin/donaciones`, `/admin/donaciones/nueva` | Administrador: registrar, confirmar, rechazar | 4.5-4.8, 4.11 |
| `/admin/donaciones/{id}/certificado` | Administrador: imprimible | 5.1-5.11 |
| `/admin/auditoria` | Administrador | 6.17 |

Cobertura de requisitos:

| Requisito | Componente o página que lo cumple |
|---|---|
| 1 Ficha de la Entidad | `IEntityProfileService`, `/admin/ficha`, `/` |
| 2 Registro de Donantes | `IDonorRegistrationService`, `NifValidator`, RateLimiter, `/cuenta/registro` |
| 3 Verificación | `IVerificationService`, `IDemoMailbox`, `IViesClient`, `/cuenta/verificar` |
| 4 Donaciones | `IDonationService`, `Money`, disparadores SQLite |
| 5 Certificado | `ICertificateService`, `CertificateTexts`, vista imprimible |
| 6 Acceso y seguridad | Identity, scrypt hasher, políticas de cookie, antiforgery, cabeceras, RateLimiter, `IAuditService` |
| 7 Protección de datos | Layout común, Casilla de Aceptación, `PrivacyAcceptedAt`, `PolicyVersion`, exportación y supresión |
| 8 Accesibilidad | Layout, foco, contraste, formularios con errores vinculados, regiones vivas, zoom |
| 9 Responsive | CSS mobile-first, reglas de 320 px y 44 px, listados apilados |
| 10 Ejecución local | SQLite en `data/`, Kestrel en localhost, comando `seed-demo` |
| 11 Mejoras | Certificado Anual, PDF, periódicas, histórico, cuadro de mando |
| 12 Desafío | Simulador IRPF, Donante recurrente, Modelo 182 |

## Data Models

```csharp
public enum DonorType { Individual, Juridico }
public enum VerificationStatus { Pendiente, Verificado }
public enum PaymentMethod { Transferencia, Domiciliacion, Tarjeta, Bizum, Efectivo, Cheque }
public enum DonationStatus { Pendiente, Confirmada, Rechazada }
public enum DonationFrequency { Mensual, Trimestral, Anual }   // solo mejoras
public enum ViesResult { Confirmado, NoConsta, NoDisponible }  // solo opcional

public sealed class EntityProfile
{
    public int Id { get; init; } = 1;          // una sola fila
    public required string Name { get; set; }
    public required string Nif { get; set; }
    public required string Address { get; set; }
    public required string Mission { get; set; }
    public required string ContactEmail { get; set; }
    public required string PurposeStatement { get; set; }   // destino de la donación (5.7)
    public bool Ley49Acogida { get; set; }
}

// ApplicationUser hereda de IdentityUser<int>; el correo y la contraseña viven en Identity.
public sealed class ApplicationUser : IdentityUser<int> { }

public sealed class Donor
{
    public int Id { get; init; }
    public int UserId { get; init; }                  // Cuenta de Identity (rol Donante)
    public DonorType Type { get; init; }              // no modificable (2.10)
    public required string FirstName { get; init; }   // nombre, o razón social en jurídicos; no modificable
    public string? LastNames { get; init; }           // solo individuales; no modificable
    public required string Nif { get; init; }         // único; no modificable
    public required string FiscalAddress { get; set; }// modificable (2.9)
    public VerificationStatus Status { get; set; }
    public DateTime PrivacyAcceptedAtUtc { get; init; }
    public required string PolicyVersion { get; init; } // versión aceptada (7.5)
    public ViesResult? Vies { get; set; }             // opcional (3.11)
    public bool IsAnonymized { get; set; }
    public bool IsDeactivated { get; set; }           // 7.12
}

public sealed class VerificationLink
{
    public int Id { get; init; }
    public int DonorId { get; init; }
    public required byte[] TokenHash { get; init; }   // SHA-256 del token; nunca el token (3.2)
    public DateTime ExpiresAtUtc { get; init; }       // creación + 24 h (3.3)
    public DateTime? UsedAtUtc { get; set; }          // marca de un solo uso (3.5)
}

public sealed class Donation
{
    public int Id { get; init; }
    public int DonorId { get; set; }
    public long AmountCents { get; set; }             // > 0 y <= 100000000
    public DateTime DonatedOn { get; set; }           // fecha, no futura
    public PaymentMethod PaymentMethod { get; set; }
    public DonationStatus Status { get; set; }
    public bool IsSimulatedPayment { get; set; }      // Pago simulado (4.9)
    public string? ConfirmedBy { get; set; }          // 4.5
    public DateTime? ConfirmedAtUtc { get; set; }
    public DonationFrequency? Frequency { get; set; } // mejora 11.3
}

public sealed class Certificate
{
    public int Id { get; init; }
    public int DonationId { get; init; }              // único: una Donación, un Certificado
    public long Number { get; init; }                 // correlativo único
    public DateTime IssuedAtUtc { get; init; }
}

public sealed class AuditEntry
{
    public int Id { get; init; }
    public DateTime OccurredAtUtc { get; init; }
    public required string UserName { get; init; }
    public required string Action { get; init; }
    public int? RecordId { get; init; }
    public string? Detail { get; init; }              // nunca NIF completo, token ni contraseña (6.18)
}

public sealed class DemoMessage                        // solo Modo demostración
{
    public int Id { get; init; }
    public DateTime CreatedAtUtc { get; init; }
    public required string To { get; init; }
    public required string Subject { get; init; }
    public required string Body { get; init; }
}
```

Esquema SQLite (fragmento de las restricciones críticas):

```sql
CREATE TABLE EntityProfiles (
  Id INTEGER PRIMARY KEY CHECK (Id = 1),
  Name TEXT NOT NULL, Nif TEXT NOT NULL, Address TEXT NOT NULL,
  Mission TEXT NOT NULL, ContactEmail TEXT NOT NULL, PurposeStatement TEXT NOT NULL,
  Ley49Acogida INTEGER NOT NULL CHECK (Ley49Acogida IN (0, 1))
);

CREATE TABLE Donors (
  Id INTEGER PRIMARY KEY,
  UserId INTEGER NOT NULL UNIQUE REFERENCES AspNetUsers(Id),
  Type TEXT NOT NULL CHECK (Type IN ('Individual', 'Juridico')),
  FirstName TEXT NOT NULL, LastNames TEXT NULL,
  Nif TEXT NOT NULL UNIQUE,
  FiscalAddress TEXT NOT NULL,
  Status TEXT NOT NULL CHECK (Status IN ('Pendiente', 'Verificado')),
  PrivacyAcceptedAtUtc TEXT NOT NULL, PolicyVersion TEXT NOT NULL,
  Vies TEXT NULL CHECK (Vies IN ('Confirmado', 'NoConsta', 'NoDisponible')),
  IsAnonymized INTEGER NOT NULL DEFAULT 0 CHECK (IsAnonymized IN (0, 1)),
  IsDeactivated INTEGER NOT NULL DEFAULT 0 CHECK (IsDeactivated IN (0, 1))
);

CREATE TABLE VerificationLinks (
  Id INTEGER PRIMARY KEY,
  DonorId INTEGER NOT NULL REFERENCES Donors(Id),
  TokenHash BLOB NOT NULL UNIQUE,
  ExpiresAtUtc TEXT NOT NULL,
  UsedAtUtc TEXT NULL
);

CREATE TABLE Donations (
  Id INTEGER PRIMARY KEY,
  DonorId INTEGER NOT NULL REFERENCES Donors(Id),
  AmountCents INTEGER NOT NULL CHECK (AmountCents > 0 AND AmountCents <= 100000000),
  DonatedOn TEXT NOT NULL,
  PaymentMethod TEXT NOT NULL CHECK (PaymentMethod IN
    ('Transferencia', 'Domiciliacion', 'Tarjeta', 'Bizum', 'Efectivo', 'Cheque')),
  Status TEXT NOT NULL CHECK (Status IN ('Pendiente', 'Confirmada', 'Rechazada')),
  IsSimulatedPayment INTEGER NOT NULL DEFAULT 0 CHECK (IsSimulatedPayment IN (0, 1)),
  ConfirmedBy TEXT NULL, ConfirmedAtUtc TEXT NULL,
  Frequency TEXT NULL CHECK (Frequency IN ('Mensual', 'Trimestral', 'Anual'))
);

CREATE TABLE Certificates (
  Id INTEGER PRIMARY KEY,
  DonationId INTEGER NOT NULL UNIQUE REFERENCES Donations(Id),
  Number INTEGER NOT NULL UNIQUE,
  IssuedAtUtc TEXT NOT NULL
);

CREATE TABLE AuditEntries (
  Id INTEGER PRIMARY KEY,
  OccurredAtUtc TEXT NOT NULL, UserName TEXT NOT NULL, Action TEXT NOT NULL,
  RecordId INTEGER NULL, Detail TEXT NULL
);

-- Una Donación con Certificado no se puede modificar (incluye Donante, fecha, importe,
-- Forma de pago y Estado) ni borrar (4.10).
CREATE TRIGGER DonationLockedByCertificateUpdate
BEFORE UPDATE OF DonorId, AmountCents, DonatedOn, PaymentMethod, Status ON Donations
WHEN EXISTS (SELECT 1 FROM Certificates c WHERE c.DonationId = OLD.Id)
BEGIN
  SELECT RAISE(ABORT, 'Donación con certificado emitido: no se puede modificar');
END;

CREATE TRIGGER DonationLockedByCertificateDelete
BEFORE DELETE ON Donations
WHEN EXISTS (SELECT 1 FROM Certificates c WHERE c.DonationId = OLD.Id)
BEGIN
  SELECT RAISE(ABORT, 'Donación con certificado emitido: no se puede borrar');
END;
```

Notas sobre el esquema:
- Las tablas de Identity (`AspNetUsers` y relacionadas) las crea su propia migración. `Donor.UserId` apunta a la Cuenta.
- La columna `Frequency` se crea desde el inicio para evitar una migración posterior. Queda vacía hasta la mejora 11.3.
- Las fechas se guardan como texto ISO-8601 en UTC, porque SQLite con EF Core no ordena `DateTimeOffset` en SQL.
- Los NIF se guardan en claro en el fichero SQLite local; el cifrado de campos no forma parte del núcleo. El fichero de base de datos queda fuera del repositorio.

## Error Handling

- **Validación de formularios (1.2, 1.3, 2.3, 2.6, 4.2, 4.3):** `Result<T>` devuelve errores por campo. La página vuelve a mostrar el formulario con los valores introducidos, un resumen al principio con `role="alert"` y cada mensaje junto a su campo, vinculado con `aria-describedby` y `aria-invalid` (8.7).
- **Mensajes que no deben revelar información:** el NIF o correo duplicado (2.5), el inicio de sesión incorrecto (6.5) y el Enlace de verificación caducado, usado o inexistente (3.6) usan un único mensaje genérico por caso.
- **Reglas de dominio (3.14, 4.7, 5.2, 5.3, 7.4):** se muestran como mensaje de página o de campo, en texto, nunca solo con color.
- **Restricciones de base de datos:** una violación de `UNIQUE` sobre el NIF se traduce al mensaje de duplicado; un disparador que bloquea una Donación con Certificado se traduce al mensaje de donación bloqueada (4.10). Ningún error de SQLite llega al usuario sin traducir.
- **Límite de peticiones (2.8, 3.8, 6.15):** el limitador responde 429 e incluye el tiempo de reintento en la cabecera `Retry-After` y en el texto de la página.
- **Token antifalsificación inválido o caducado:** respuesta 400 con un mensaje para recargar la página.
- **Acceso indebido (6.7, 6.8):** un Donante que pide datos de otro recibe 404; un Donante que pide una página de administración recibe 403.
- **VIES no disponible (3.12):** el registro se completa con el resultado No disponible; nunca se bloquea.
- **Sesión caducada (6.9):** redirección al inicio de sesión con el mensaje de sesión finalizada por inactividad.
- **Errores no controlados:** página de error genérica, sin trazas de pila ni datos personales en el registro.

## Security Design

- HTTPS con redirección automática. HSTS solo fuera de desarrollo. Kestrel ligado solo a `localhost` / 127.0.0.1 (10.3).
- Cabeceras en todas las respuestas (6.11): `Content-Security-Policy: default-src 'self'; frame-ancestors 'none'; form-action 'self'`, `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY` y `Referrer-Policy: no-referrer`. Sin JavaScript ni estilos en línea, así que la CSP no necesita excepciones.
- `Cache-Control: no-store` en todas las páginas privadas (6.12).
- Cookie de sesión con `HttpOnly`, `SameSite=Strict` y, salvo en desarrollo local por HTTP, `Secure` (6.13). Caducidad deslizante de 30 minutos de inactividad (6.9). Al iniciar sesión se regenera el identificador de sesión y se invalida el anterior (6.6).
- Contraseñas con **scrypt** (N=2^17, r=8, p=1) y sal aleatoria de 16 bytes por Cuenta (6.3), mediante un `IPasswordHasher<ApplicationUser>` propio que llama a `Org.BouncyCastle.Crypto.Generators.SCrypt.Generate`. El formato almacenado incluye versión, parámetros, sal y resumen. Cada hash consume unos 128 MiB; un `SemaphoreSlim` limita los hashes concurrentes (por defecto 2) para acotar el consumo de memoria, y el limitador de peticiones acota los intentos de registro y acceso. Política de contraseña de 12 a 128 caracteres (2.6).
- Identity con bloqueo de cuenta: `MaxFailedAccessAttempts = 5`, `DefaultLockoutTimeSpan = 15 minutos`, `AllowedForNewUsers = true` (6.4), fijados en código.
- Limitador de peticiones de ASP.NET Core, con partición por Dirección de origen: 5 registros por hora (2.8), 3 reenvíos de verificación por hora (3.8) y 10 intentos de acceso por minuto (6.15).
- Enlaces de verificación: token aleatorio de 256 bits; se guarda solo su SHA-256, nunca el token en claro (3.2, 6.18); caducan a las 24 horas (3.3) y son de un solo uso (3.5).
- Roles: las páginas de `/admin` exigen rol Administrador; un Donante recibe 403 (6.8). Las de `/donante` exigen rol Donante. El acceso a recursos de otro Donante responde 404 (6.7).
- Token antifalsificación en todos los formularios POST (6.10). Salida codificada por Razor; nunca `Html.Raw` con datos del usuario (6.16).
- Consultas con EF Core parametrizado; no se concatena SQL con datos de usuario.
- Credenciales iniciales del Administrador y secreto de sesión desde variables de entorno (`DONATIONS_ADMIN_USER`, `DONATIONS_ADMIN_PASSWORD`); si faltan, se generan de forma aleatoria o no se crea el usuario, y nunca salen del código ni de ficheros versionados (6.14).
- Auditoría de las acciones del 6.17 (alta, verificación, bloqueo, confirmación o rechazo de Donación, emisión de Certificado, exportación y supresión), sin contraseñas, tokens ni NIF completos (6.18).

## Legal, Privacy and Consent Design

- El layout común incluye enlaces a Aviso Legal y Política de Privacidad en el pie de todas las páginas (7.1).
- Cada formulario que recoge datos personales muestra la información básica por capas: responsable (la Entidad), finalidad (gestión de donaciones y emisión de certificados), base jurídica, derechos del RGPD y enlace a la Política (7.2). Donde VIES está habilitado, se indica que el NIF de los Donantes Jurídicos se consulta en VIES (7.8).
- La Casilla de Aceptación del registro aparece sin marcar (7.3). Si llega sin marcar, el registro se rechaza con un motivo visible (7.4). Se guardan la fecha y hora de aceptación y la Versión de la Política aceptada (7.5).
- Los formularios piden solo los datos necesarios para registrar Donantes, Donaciones y Certificados (7.6). El registro pide correo (para la Cuenta y la verificación) pero no teléfono.
- El Aviso Legal y la Política de Privacidad se marcan como textos orientativos de borrador (7.7).
- Extras opcionales: enmascarado del NIF en listados (7.9), consulta y descarga en JSON de los datos propios (7.10) y supresión de datos propios, que borra al Donante sin Donaciones Confirmadas (7.11) y desactiva la Cuenta conservando lo mínimo fiscal cuando las tiene (7.12).

## Accessibility and Responsive Design

Criterios de diseño, para WCAG 2.1 AA:
- Enlace "Saltar al contenido" como primer elemento del layout. Una sola `h1` por página, encabezados sin saltos de nivel, `lang="es"` en `<html>`, y regiones de cabecera, navegación, principal y pie (8.6).
- Todo operable con teclado (8.1). Foco visible con contorno de 3 píxeles en todos los elementos interactivos (8.2).
- Contraste mínimo de 4,5:1 para el texto normal; los pares de color se comprueban antes de fijar la hoja de estilos (8.3).
- Todo campo de formulario tiene `<label>` visible (8.4). Las imágenes informativas tienen `alt` descriptivo y las decorativas `alt=""` (8.5).
- Los errores de validación se describen con texto junto al campo y se vinculan a él (8.7). El resultado de una acción se expone en una región `aria-live` que el lector anuncia sin mover el foco (8.8).
- Texto en unidades relativas (`rem`), ampliable al 200 % sin pérdida de contenido (8.9).
- Diseño mobile-first sin anchos fijos; desde 320 píxeles no hay desplazamiento horizontal (9.1). Los controles interactivos miden al menos 44 por 44 píxeles (9.2).
- Punto de corte en 768 píxeles: por debajo, cada fila de los listados se muestra como bloque con etiquetas (9.3, opcional).

## Testing Strategy

- **Pruebas unitarias con ejemplos:** `NifValidator` con DNI, NIE y CIF de referencia y entradas malformadas; `Money` con casos límite (0, 0,01, 1.000.000, 1.000.000,01, "1,234"); `NifMasking`; textos del certificado.
- **Pruebas basadas en propiedades (FsCheck.Xunit):** una por cada propiedad de la sección siguiente, con 100 casos por defecto y un generador explícito de datos válidos e inválidos. El tiempo se controla con un `TimeProvider` fijo.
- **Pruebas de integración (Mvc.Testing con SQLite en fichero temporal):**
  - Flujo completo: registro de Donante, verificación por el Buzón de demostración, declaración de Donación, confirmación por el Administrador, emisión de Certificado y página imprimible.
  - Seguridad: redirección sin sesión, 403 de Donante en `/admin`, 404 por acceso a recursos de otro Donante, bloqueo tras 5 intentos, límites por IP (registro, reenvío, acceso), token antifalsificación, cabeceras y `Cache-Control: no-store`, regeneración de la sesión, auditoría sin NIF completo.
  - VIES opcional con un manejador HTTP falso: Confirmado, No consta, error y tiempo de espera.
  - Disparadores: un `UPDATE` o `DELETE` sobre una Donación con Certificado falla.
- **Comprobaciones de accesibilidad:** analizador automático (axe) sobre las páginas públicas, de Donante y de administración, más revisión manual con teclado. Las incidencias críticas se corrigen antes de la demo.
- **Comprobaciones responsive:** navegador automatizado (Playwright) a 320 píxeles, comprobando que no hay desplazamiento horizontal y que los controles miden al menos 44 píxeles.
- **Datos de demostración:** el comando `seed-demo` se prueba como integración; todos los NIF superan `NifValidator` y las contraseñas son aleatorias.

## Correctness Properties

*Una propiedad es una característica o comportamiento que debe cumplirse en todas las ejecuciones válidas del sistema. Es un puente entre la especificación legible por personas y la verificación automática.*

### Property 1: Validación de NIF por letra o dígito de control y por tipo de Donante
Para cualquier número entero n entre 0 y 99999999, el DNI formado por n a ocho dígitos con la letra `TRWAGMYFPDXBNJZSQVHLCKE[n % 23]` es válido y de tipo DNI, y el mismo DNI con cualquier otra letra es inválido. Para cualquier NIE con prefijo X, Y o Z, el resultado coincide con el del DNI que resulta de sustituir el prefijo por 0, 1 o 2. Para cualquier NIF válido, el registro acepta el NIF como Donante Individual solo si su tipo es DNI o NIE, y como Donante Jurídico solo si su tipo es CIF.
**Validates: Requirements 1.2, 2.3, 2.4**

### Property 2: Importe de la Donación
Para cualquier importe en céntimos c con 0 < c <= 100000000, `Money.TryParse(Money.Format(c))` devuelve verdadero y el valor c. Para cualquier cadena decimal cuyo valor sea menor o igual que cero, mayor que 1.000.000 de euros, o que tenga más de dos decimales, `Money.TryParse` devuelve falso.
**Validates: Requirements 4.2**

### Property 3: Forma de pago y fecha de la Donación
Para cualquier entrada de Donación de un Donante Verificado, la declaración se acepta solo si la Forma de pago pertenece a la lista cerrada (transferencia, domiciliación, tarjeta, Bizum, efectivo, cheque) y la fecha no es posterior a la fecha actual; en otro caso se rechaza con el campo indicado.
**Validates: Requirements 4.3, 4.4**

### Property 4: Ciclo de vida del Enlace de verificación
Para cualquier Enlace de verificación, el Sistema guarda solo el resumen de su token y nunca el token en claro; una consulta GET no cambia el Estado de verificación cualquiera que sea el número de consultas; la primera confirmación válida pasa el Donante a Verificado e invalida el enlace, y cualquier uso posterior, un enlace caducado a las 24 horas, uno ya usado o uno inexistente se rechazan con el mismo resultado; y al emitir un nuevo enlace solo el último queda vigente.
**Validates: Requirements 3.2, 3.3, 3.4, 3.5, 3.6, 3.7**

### Property 5: Estado inicial y transiciones de la Donación
Para cualquier Donante Verificado, una Donación declarada fuera de Modo demostración nace Pendiente, una declarada en Modo demostración nace Confirmada y marcada como Pago simulado, y una registrada por el Administrador nace Confirmada. Para cualquier secuencia de operaciones de confirmación y rechazo, una confirmación o un rechazo cambia el Estado solo si la Donación está Pendiente, y lo deja sin cambios en cualquier otro Estado.
**Validates: Requirements 4.1, 4.5, 4.6, 4.7, 4.8, 4.9**

### Property 6: Elegibilidad del Certificado
Para cualquier combinación de Estado de la Donación, Estado de verificación del Donante y marca de acogida a la Ley 49/2002 de la Entidad, el Sistema emite el Certificado si y solo si la Donación está Confirmada, el Donante está Verificado y la Entidad está acogida a la Ley 49/2002; en cualquier otro caso no lo emite e indica el motivo.
**Validates: Requirements 3.14, 5.1, 5.2, 5.3**

### Property 7: Contenido del Certificado
Para cualquier Donante, Donación Confirmada y Ficha de la Entidad válidos, el Certificado generado contiene el NIF, el nombre o razón social y el domicilio del Donante, la denominación, el NIF y el domicilio de la Entidad, la fecha y el importe de la Donación, el destino de la Donación, la mención de mecenazgo y la mención de carácter irrevocable; e incluye la leyenda de datos ficticios si y solo si el Modo demostración está activo.
**Validates: Requirements 5.4, 5.5, 5.6, 5.7, 5.8, 5.11**

### Property 8: Numeración correlativa del Certificado
Para cualquier secuencia de Donaciones elegibles sin Certificado, emitir sus Certificados en orden asigna Números únicos, y cada número es el anterior más uno, empezando por el siguiente al último número existente.
**Validates: Requirements 5.9**

### Property 9: Idempotencia de la emisión
Para cualquier Donación con Certificado emitido, solicitar su Certificado cualquier número de veces devuelve el mismo Número y la misma fecha de emisión, y la tabla de Certificados no aumenta de tamaño.
**Validates: Requirements 5.10**

### Property 10: Inmutabilidad de la Donación con Certificado
Para cualquier Donación con Certificado emitido, cualquier intento de cambiar su Donante, su fecha, su importe, su Forma de pago o su Estado, o de eliminarla, deja los valores almacenados sin cambios.
**Validates: Requirements 4.10**

### Property 11: Aislamiento entre Donantes
Para cualquier par de Donantes distintos, toda solicitud de una Donación, un Certificado o unos datos que pertenecen al otro Donante se responde como si el recurso no existiera.
**Validates: Requirements 6.7**

### Property 12: Enmascarado del NIF
Para cualquier NIF válido, su representación enmascarada tiene la misma longitud que el original, muestra exactamente sus cuatro últimos caracteres y sustituye el resto por asteriscos.
**Validates: Requirements 7.9**

### Property 13: Supresión y conservación fiscal
Para cualquier Donante, si no tiene Donaciones Confirmadas su supresión borra sus datos personales, y si tiene Donaciones Confirmadas su supresión desactiva la Cuenta y conserva los importes y las fechas de esas Donaciones sin sus datos personales originales.
**Validates: Requirements 7.11, 7.12**

### Property 14: Total del Certificado Anual
Para cualquier conjunto de Donaciones Confirmadas de un Donante, el total del Certificado Anual de un Ejercicio es igual a la suma de los importes de sus Donaciones Confirmadas de ese año; añadir una Donación Confirmada de ese año aumenta el total en su importe, y las Donaciones de otros años no modifican el total.
**Validates: Requirements 11.1**

### Property 15: Cálculo de la deducción del IRPF
Para cualquier importe anual donado por un Donante Individual, el Simulador aplica el 80 % a los primeros 250 euros y el 40 % al resto, o el 45 % al resto cuando el Donante es recurrente, con tramos y porcentajes configurables; la deducción es monótona no decreciente respecto al importe donado.
**Validates: Requirements 12.1, 12.3**

Reflexión sobre las propiedades: se han combinado las reglas del ciclo de vida del Enlace de verificación en una sola propiedad (4), las tres reglas de elegibilidad del certificado en otra (6) y las transiciones de la Donación en otra (5), para evitar propiedades redundantes. Las demás reglas del requisito 6 (cabeceras, cookies, bloqueo, límites de peticiones, auditoría, antiforgery), la accesibilidad (8), el responsive (9), la ejecución local (10) y el formato del Modelo 182 (12.4) se verifican con pruebas de ejemplo, de integración y comprobaciones automáticas, porque no son propiedades generables de forma útil.

## Open Questions and Assumptions

- **Textos legales y menciones del certificado (5.5, 5.7, 5.8, 7.x):** son borradores. Deben revisarse con asesoría fiscal y con el artículo 24 de la Ley 49/2002 antes de la demo.
- **VIES (3.11-3.13):** confirma que un número de IVA existe, pero no prueba que el nombre corresponda al NIF; por eso solo es información adicional. La única comprobación de titularidad la ofrece la AEAT con certificado electrónico, fuera del alcance.
- **Conservación tras suprimir o anonimizar (7.11, 7.12):** se supone que los importes y fechas de las Donaciones Confirmadas se conservan por obligaciones contables. Debe confirmarse el plazo legal de conservación.
- **Parámetros de scrypt y concurrencia (6.3):** N=2^17, r=8, p=1 consume unos 128 MiB por hash; el límite de hashes concurrentes se fija en 2 por defecto y se ajusta a la memoria del equipo de la demo.
- **Tramos del IRPF y Donante recurrente (12.1-12.3):** los porcentajes 80/40/45 y el umbral de 250 euros se configuran fuera del código, porque cambian con la normativa. El equipo fija los valores vigentes antes de activar el desafío.
- **Formato del Modelo 182 (12.4):** debe seguir el diseño de registro publicado por la AEAT, que hay que consultar antes de implementarlo.
- **Límites de bloqueo, sesión y peticiones (6.4, 6.9, 6.15, 2.8, 3.8):** 5 intentos, 15 minutos de bloqueo, 30 minutos de inactividad, 5 registros/hora, 3 reenvíos/hora y 10 accesos/minuto son valores propuestos y fáciles de cambiar en la configuración.
