# Design Document

## Overview
Plataforma web local para que una ONG gestione su Ficha de la Entidad, sus Donantes, sus Donaciones en dinero y los Certificados de Donación que permiten a cada persona donante deducirse su aportación en el IRPF según la Ley 49/2002.

La aplicación se construye en C# sobre ASP.NET Core en .NET 10 (LTS), con páginas renderizadas en servidor (Razor Pages), base de datos SQLite mediante EF Core y autenticación con ASP.NET Core Identity. Se ejecuta en localhost y no depende de servicios externos. El núcleo obligatorio cubre los requisitos 1 a 9. Las mejoras (10) y el desafío (11) se diseñan como funciones opcionales que se activan solo cuando el núcleo funciona.

## Key Decisions

| # | Decisión | Elección | Motivo | Alternativa descartada |
|---|---|---|---|---|
| 1 | Lenguaje y runtime | C# sobre .NET 10 LTS, con soporte hasta noviembre de 2028 | Tipado estático, codificación de salida y protección CSRF integradas en el framework, hash de contraseñas y bloqueo de cuenta incluidos, y pocas dependencias de terceros | TypeScript con Node 24: no requiere instalar nada, pero cada paquete npm añade superficie de ataque. Python no está instalado en el equipo |
| 2 | Versión del SDK | Instalar el SDK de .NET 10 antes de empezar | El SDK 9 instalado dejó de recibir parches de seguridad el 10 de noviembre de 2026 | Usar .NET 9: sin parches de seguridad desde esa fecha |
| 3 | Interfaz | Razor Pages renderizado en servidor, con JavaScript mínimo | HTML accesible por defecto, formularios con token antifalsificación y menos piezas que mantener en 3 horas | SPA con API REST: más código, más superficie de autenticación y más riesgo de incumplir WCAG |
| 4 | Persistencia | SQLite con EF Core | Lo exige el reto (localhost, sin servicios cloud). EF Core parametriza las consultas y gestiona las migraciones | PostgreSQL del borrador anterior: requiere servidor propio |
| 5 | Importes | Enteros en céntimos (`long`) | Evita errores de coma flotante y permite sumar totales exactos en SQL | `decimal` guardado como texto en SQLite, que no suma bien en consultas |
| 6 | Autenticación | ASP.NET Core Identity con EF Core y cookie de sesión | Hash de contraseñas con sal y bloqueo por intentos fallidos gestionados por el framework | JWT del borrador anterior: innecesario en una aplicación de páginas renderizadas |
| 7 | Certificado imprimible | HTML con hoja de estilos de impresión en el núcleo | Se imprime desde el navegador sin dependencias | — |
| 8 | PDF (mejora) | QuestPDF | Su licencia es gratuita para ONG, organizaciones sin ánimo de lucro y proyectos de código abierto | Generación con navegador sin librería, que no ofrece un fichero PDF propio |
| 9 | Pruebas | xUnit, FsCheck.Xunit para pruebas basadas en propiedades, y Microsoft.AspNetCore.Mvc.Testing para integración | FsCheck genera 100 casos por propiedad por defecto y se integra con xUnit mediante el atributo `[Property]` | Pruebas solo con ejemplos: no cubren combinaciones de datos generados |
| 10 | Pago y correo | Fuera del alcance | El briefing exige localhost sin servicios cloud externos. La donación se registra con su Forma de pago | Pasarela de pago y SMTP del borrador anterior |
| 11 | Alta de donantes | Lo registra el personal de la Entidad | El núcleo no incluye portal de donantes | Autoservicio de donantes: se deja como supuesto a confirmar |

## Architecture

```mermaid
graph TD
    U["Navegador en localhost"] -->|HTTPS| R["Razor Pages"]
    R --> P["Páginas públicas: inicio, Aviso Legal, Política de Privacidad"]
    R --> A["Área de administración con sesión"]
    P --> S["Servicios de dominio"]
    A --> S
    S --> V["NifValidator y Money"]
    S --> C["CertificateService"]
    S --> AU["AuditService"]
    S --> E["EF Core"]
    C --> Q["QuestPDF (mejora)"]
    E --> D[("SQLite local")]
    I["ASP.NET Core Identity"] --> D
```

Reglas de la arquitectura:
- Las páginas no contienen reglas de negocio. Solo llaman a los servicios y muestran el resultado.
- `NifValidator` y `Money` son funciones puras sin acceso a base de datos. Así se prueban con propiedades.
- Las restricciones críticas se repiten en la base de datos (claves únicas, `CHECK` y disparadores), de modo que una escritura directa tampoco puede saltarse las reglas.

## Components and Interfaces

### Validación pura

```csharp
public static class NifValidator
{
    // Acepta DNI, NIE y CIF. Normaliza mayúsculas, espacios y guiones antes de validar.
    public static NifValidationResult Validate(string? raw);
}

public sealed record NifValidationResult(bool IsValid, string? ErrorMessage);

public static class Money
{
    // "12,50" o "12.50" -> 1250. Rechaza valores menores o iguales a cero y más de dos decimales.
    public static bool TryParse(string? input, out long cents);

    // 1250 -> "12,50". El símbolo del euro se añade solo en la vista.
    public static string Format(long cents);
}
```

Reglas de `NifValidator`:
- DNI: ocho dígitos seguidos de una letra. La letra es `TRWAGMYFPDXBNJZSQVHLCKE[n % 23]`, donde `n` son los ocho dígitos.
- NIE: prefijo X, Y o Z, siete dígitos y una letra. Para validarlo, el prefijo se sustituye por 0, 1 o 2 y se aplica la regla del DNI.
- CIF: letra inicial válida, siete dígitos y carácter de control. Su cálculo sigue el algoritmo oficial, y se prueba con CIF de referencia.

### Servicios de dominio

```csharp
public sealed record FieldError(string Field, string Message);

// Resultado tipado: los errores van unidos al campo para mostrarlos junto a él (requisito 7.7).
public sealed record Result<T>(T? Value, IReadOnlyList<FieldError> Errors)
{
    public bool IsSuccess => Errors.Count == 0;
}

public interface IEntityProfileService
{
    Task<Result<EntityProfile>> SaveAsync(EntityProfileInput input, CancellationToken ct);
    Task<EntityProfile?> GetAsync(CancellationToken ct);
}

public interface IDonorService
{
    Task<Result<Donor>> CreateAsync(DonorInput input, CancellationToken ct);   // 2.1, 2.2, 2.3, 2.4, 6.4
    Task<Result<Donor>> UpdateAsync(int donorId, DonorInput input, CancellationToken ct); // 2.5
    Task<IReadOnlyList<Donor>> ListAsync(CancellationToken ct);                 // 2.5, 6.7
}

public interface IDonationService
{
    Task<Result<Donation>> RegisterAsync(DonationInput input, CancellationToken ct); // 3.1, 3.2, 3.3
    Task<IReadOnlyList<Donation>> ListAsync(CancellationToken ct);                  // 3.5
}

public interface ICertificateService
{
    // Idempotente: si la donación ya tiene certificado, devuelve el existente (4.7).
    Task<Result<CertificateDocument>> IssueOrGetAsync(int donationId, CancellationToken ct);
}

public sealed record CertificateDocument(
    long Number,
    DateTimeOffset IssuedAt,
    PartyIdentity Donor,
    PartyIdentity Entity,
    long AmountCents,
    DateOnly DonatedOn);

public sealed record PartyIdentity(string Name, string Nif, string? Address);

public static class CertificateTexts
{
    // Textos fijos. Deben revisarse con asesoría fiscal antes de la entrega.
    public const string Mecenazgo = "La entidad está incluida entre las entidades beneficiarias del mecenazgo según la Ley 49/2002.";
    public const string Irrevocable = "Esta donación tiene carácter irrevocable.";
}

public interface IAuditService
{
    // Registra la acción sin NIF completo ni contraseñas (5.9).
    Task RecordAsync(string userName, string action, int? recordId, string? detail, CancellationToken ct);
}
```

Reglas de `ICertificateService.IssueOrGetAsync`:
1. Si la Ficha de la Entidad no está acogida a la Ley 49/2002, devuelve error con el motivo y no emite nada (4.8).
2. Si la donación ya tiene certificado, devuelve ese certificado sin crear otro registro (4.7).
3. Si no, dentro de una única transacción inserta el certificado con el siguiente número correlativo. La restricción `UNIQUE` sobre `Number` impide duplicados (4.6).

Reglas de `IDonationService.RegisterAsync`: valida el importe con `Money.TryParse` y la Forma de pago contra la lista cerrada. El donante debe existir.

### Páginas y rutas

| Ruta | Acceso | Requisitos |
|---|---|---|
| `/` | Público: denominación, NIF y mención de la Ley 49/2002 | 1.3, 6.1 |
| `/aviso-legal`, `/politica-privacidad` | Público | 6.1 |
| `/cuenta/acceder` | Público: inicio de sesión | 5.1 |
| `/admin/ficha` | Administrador | 1.1, 1.2 |
| `/admin/donantes`, `/admin/donantes/nuevo`, `/admin/donantes/{id}/editar` | Administrador | 2.1 a 2.5, 6.2 a 6.6 |
| `/admin/donaciones`, `/admin/donaciones/nueva` | Administrador | 3.1 a 3.5 |
| `/admin/donaciones/{id}/certificado` | Administrador: página imprimible | 4.1 a 4.8 |
| `/admin/auditoria` | Administrador | 5.9 |

Cobertura de requisitos:

| Requisito | Componente o página que lo cumple |
|---|---|
| 1 Ficha de la Entidad | `IEntityProfileService`, `/admin/ficha`, `/` |
| 2 Alta de donantes | `IDonorService`, `NifValidator`, `/admin/donantes` |
| 3 Donaciones | `IDonationService`, `Money`, disparadores SQLite |
| 4 Certificado | `ICertificateService`, `CertificateTexts`, vista imprimible |
| 5 Seguridad | Identity, políticas de cookie, token antifalsificación, cabeceras, `IAuditService` |
| 6 Protección de datos | Layout común, casilla de aceptación, `Donor.PrivacyAcceptedAt` |
| 7 Accesibilidad | Layout, estilos de foco y contraste, formularios con errores vinculados |
| 8 Responsive | CSS mobile-first, reglas de 320 px y 44 px |
| 9 Ejecución local | SQLite en `data/`, carga de demostración |
| 10 Mejoras | `IAnnualCertificateService`, exportación PDF, donaciones periódicas |
| 11 Desafío | Simulador IRPF con tipos configurables, exportación Modelo 182 |

## Data Models

Clases principales:

```csharp
public enum DonorType { Individual, Juridico }
public enum PaymentMethod { Transferencia, Domiciliacion, Tarjeta, Bizum, Efectivo, Cheque }
public enum DonationFrequency { Mensual, Trimestral, Anual }   // solo mejoras

public sealed class EntityProfile
{
    public int Id { get; init; } = 1;          // una sola fila
    public required string Name { get; set; }
    public required string Nif { get; set; }
    public bool Ley49Acogida { get; set; }
}

public sealed class Donor
{
    public int Id { get; init; }
    public DonorType Type { get; set; }
    public required string FirstName { get; set; }   // nombre, o razón social en jurídicos
    public string? LastNames { get; set; }           // solo individuales
    public required string Nif { get; set; }         // único
    public required string FiscalAddress { get; set; }
    public DateTimeOffset PrivacyAcceptedAt { get; init; }
    public bool IsAnonymized { get; set; }           // mejora 6.8
}

public sealed class Donation
{
    public int Id { get; init; }
    public int DonorId { get; set; }
    public long AmountCents { get; set; }            // > 0
    public DateOnly DonatedOn { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public DonationFrequency? Frequency { get; set; } // mejora 10.3
}

public sealed class Certificate
{
    public int Id { get; init; }
    public int DonationId { get; init; }             // único: una donación, un certificado
    public long Number { get; init; }                // correlativo único
    public DateTimeOffset IssuedAt { get; init; }
}

public sealed class AuditEntry
{
    public int Id { get; init; }
    public DateTimeOffset OccurredAt { get; init; }
    public required string UserName { get; init; }
    public required string Action { get; init; }
    public int? RecordId { get; init; }
    public string? Detail { get; init; }             // nunca NIF completo
}
```

Esquema SQLite:

```sql
CREATE TABLE EntityProfiles (
  Id INTEGER PRIMARY KEY CHECK (Id = 1),
  Name TEXT NOT NULL,
  Nif TEXT NOT NULL,
  Ley49Acogida INTEGER NOT NULL CHECK (Ley49Acogida IN (0, 1))
);

CREATE TABLE Donors (
  Id INTEGER PRIMARY KEY,
  Type TEXT NOT NULL CHECK (Type IN ('Individual', 'Juridico')),
  FirstName TEXT NOT NULL,
  LastNames TEXT NULL,
  Nif TEXT NOT NULL UNIQUE,
  FiscalAddress TEXT NOT NULL,
  PrivacyAcceptedAt TEXT NOT NULL,
  IsAnonymized INTEGER NOT NULL DEFAULT 0 CHECK (IsAnonymized IN (0, 1))
);

CREATE TABLE Donations (
  Id INTEGER PRIMARY KEY,
  DonorId INTEGER NOT NULL REFERENCES Donors(Id),
  AmountCents INTEGER NOT NULL CHECK (AmountCents > 0),
  DonatedOn TEXT NOT NULL,
  PaymentMethod TEXT NOT NULL CHECK (PaymentMethod IN
    ('Transferencia', 'Domiciliacion', 'Tarjeta', 'Bizum', 'Efectivo', 'Cheque')),
  Frequency TEXT NULL CHECK (Frequency IN ('Mensual', 'Trimestral', 'Anual'))
);

CREATE TABLE Certificates (
  Id INTEGER PRIMARY KEY,
  DonationId INTEGER NOT NULL UNIQUE REFERENCES Donations(Id),
  Number INTEGER NOT NULL UNIQUE,
  IssuedAt TEXT NOT NULL
);

CREATE TABLE AuditEntries (
  Id INTEGER PRIMARY KEY,
  OccurredAt TEXT NOT NULL,
  UserName TEXT NOT NULL,
  Action TEXT NOT NULL,
  RecordId INTEGER NULL,
  Detail TEXT NULL
);

-- Una donación con certificado no se puede modificar ni borrar (3.4).
CREATE TRIGGER DonationLockedByCertificateUpdate
BEFORE UPDATE ON Donations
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
- La columna `Frequency` se crea desde el inicio para evitar una migración posterior. Queda vacía hasta la mejora 10.3.
- Las tablas de Identity (`AspNetUsers` y relacionadas) las crea su propia migración.
- Los NIF se guardan en claro en el fichero SQLite local. El cifrado de campos no forma parte del núcleo. El fichero de base de datos queda fuera del repositorio.

## Error Handling

- **Validación de formularios (requisitos 2.3, 3.2, 1.2):** `Result<T>` devuelve errores por campo. La página vuelve a mostrar el formulario con los valores introducidos, un resumen de errores al principio y cada mensaje junto a su campo, vinculado con `aria-describedby` (7.7).
- **Reglas de dominio (4.8, 6.4, 2.4):** se muestran como mensaje de página o de campo, en texto. Nunca solo con color.
- **Restricciones de base de datos:** una violación de `UNIQUE` se traduce al mensaje de NIF duplicado (2.4). Un disparador que bloquea una modificación se traduce a un mensaje de donación bloqueada (3.4). Ningún error de SQLite llega al usuario sin traducir.
- **Inicio de sesión:** el mensaje de credenciales incorrectas es genérico, para no revelar si una cuenta existe. Si la cuenta está bloqueada, la página lo indica con el tiempo restante.
- **Token antifalsificación inválido o caducado:** respuesta 400 con un mensaje para recargar la página. No se procesa el formulario.
- **Errores no controlados:** página de error genérica, sin trazas de pila. El registro de errores nunca incluye NIF, nombres ni contraseñas.
- **Sesión caducada (5.8):** redirección al inicio de sesión con el mensaje de sesión finalizada por inactividad.

## Security Design

- HTTPS con redirección automática. HSTS solo fuera de desarrollo.
- Cabeceras en todas las respuestas (5.7): `Content-Security-Policy: default-src 'self'; frame-ancestors 'none'; form-action 'self'`, `X-Content-Type-Options: nosniff` y `X-Frame-Options: DENY`. La aplicación no usa JavaScript en línea, así que la política no necesita excepciones.
- Cookie de sesión con `HttpOnly`, `Secure` y `SameSite=Strict`. Caducidad deslizante de 30 minutos de inactividad (5.8).
- Identity con `LockoutOptions`: `MaxFailedAccessAttempts = 5`, `DefaultLockoutTimeSpan = 15 minutos`, `AllowedForNewUsers = true` (5.4). Estos valores se fijan en código y no dependen de los valores por defecto.
- Contraseñas con hash gestionado por Identity. Política de contraseña mínima de 12 caracteres. Nunca se guardan en claro (5.3).
- Credenciales iniciales del Administrador desde variables de entorno (`DONATIONS_ADMIN_USER`, `DONATIONS_ADMIN_PASSWORD`). Si no existen en el primer arranque, la aplicación no crea el usuario y muestra una instrucción (5.5). La configuración local con secretos queda fuera del repositorio.
- Token antifalsificación en todos los formularios: Razor Pages lo aplica a las peticiones POST (5.6).
- Las consultas usan EF Core con parámetros. No se concatena SQL con datos de usuario.
- El registro de auditoría guarda acción, fecha, usuario e identificador del registro. Nunca guarda contraseñas ni NIF completos (5.9).

## Legal, Privacy and Consent Design

- El layout común incluye enlaces a Aviso Legal y Política de Privacidad en el pie de cada página (6.1).
- Cada formulario que recoge datos muestra la información básica del tratamiento: responsable (la Entidad), finalidad (gestión de donaciones y emisión de certificados), base jurídica (obligación fiscal y relación de donación), derechos del RGPD y enlace a la Política de Privacidad. Esta información se muestra por capas: el resumen en el formulario y el detalle en la política (6.2).
- La Casilla de Aceptación del alta de Donante aparece sin marcar. Si llega sin marcar, el alta se rechaza con un motivo visible (6.3, 6.4). La fecha y hora de aceptación se guardan en `PrivacyAcceptedAt` (6.5).
- Los formularios piden solo los datos necesarios para registrar donantes, donaciones y certificados (6.6). El alta de donante no pide correo electrónico ni teléfono.
- Los textos legales del prototipo son borradores orientativos. Se marcan como tales en la propia página.

## Accessibility and Responsive Design

Criterios de diseño del proyecto, pensados para WCAG 2.1 AA:
- Enlace "Saltar al contenido" como primer elemento del layout. Una sola `h1` por página, encabezados sin saltos de nivel, `lang="es"` en `<html>`, y regiones de cabecera, navegación, principal y pie (7.6).
- Foco visible con contorno de 3 píxeles en todos los elementos interactivos (7.2). Ningún control depende solo del ratón (7.1).
- Contraste mínimo de 4,5:1 para el texto normal. Los pares de color se comprueban antes de fijar la hoja de estilos (7.3).
- Todo campo de formulario tiene `<label>` visible. Las imágenes informativas tienen `alt` descriptivo y las decorativas `alt=""` (7.4, 7.5).
- Diseño mobile-first sin anchos fijos. Desde 320 píxeles no hay desplazamiento horizontal (8.1). Los controles interactivos tienen un área de al menos 44 por 44 píxeles (8.2).
- Puntos de corte: 768 píxeles para la vista de tableta y los listados apilados de la mejora (8.3). Por debajo de 768 píxeles, cada fila del listado se muestra como bloque con etiquetas.

## Testing Strategy

- **Pruebas unitarias con ejemplos:** `NifValidator` con casos concretos (DNI, NIE, CIF de referencia y entradas malformadas), `Money` con casos límite (0, 0,01, 1000000, "1,234"), y `CertificateTexts`.
- **Pruebas basadas en propiedades (FsCheck.Xunit):** una prueba por cada propiedad de la sección de propiedades. Usan 100 casos por defecto, que es el mínimo del proyecto. Cada prueba tiene un generador explícito para sus datos válidos e inválidos.
- **Pruebas de integración (Microsoft.AspNetCore.Mvc.Testing con SQLite en memoria o en fichero temporal):**
  - Flujo completo: alta de donante, registro de donación, emisión de certificado y página imprimible.
  - Seguridad: redirección sin sesión, bloqueo tras 5 intentos, token antifalsificación, cabeceras en todas las respuestas, auditoría sin NIF completo.
  - Disparadores: un `UPDATE` o `DELETE` sobre una donación con certificado falla.
- **Comprobaciones de accesibilidad:** un analizador automático (axe) sobre las páginas públicas y de administración, más revisión manual con teclado en el flujo completo. Las incidencias se corrigen antes de la demo.
- **Comprobaciones responsive:** navegador automatizado (Playwright) con ventana de 320 píxeles, comprobando que el ancho del documento no supera el de la ventana y que los controles miden al menos 44 píxeles.
- **Datos de demostración:** la carga de datos ficticios se prueba como un ejemplo de integración. Todos sus NIF deben superar `NifValidator`.

## Correctness Properties

Property 1: Para cualquier número entero n entre 0 y 99999999, el DNI formado por n con ocho dígitos y la letra calculada con `TRWAGMYFPDXBNJZSQVHLCKE[n % 23]` es válido, y el mismo DNI con cualquier otra letra es inválido. Para cualquier NIE con prefijo X, Y o Z, el resultado coincide con el del DNI que resulta de sustituir el prefijo por 0, 1 o 2.
**Validates: Requirements 1.2, 2.3, 2.5, 9.3**

Property 2: Para cualquier importe en céntimos c mayor que cero, `Money.TryParse(Money.Format(c))` devuelve verdadero y el valor c. Para cualquier cadena decimal cuyo valor sea menor o igual que cero, o que tenga más de dos decimales, `Money.TryParse` devuelve falso.
**Validates: Requirements 3.2**

Property 3: Para cualquier Donante, Donación y Ficha de la Entidad válidos, el texto del Certificado de Donación generado contiene el NIF y el nombre del Donante, el NIF de la Entidad, la fecha y el importe de la Donación, la mención de mecenazgo y la mención de carácter irrevocable.
**Validates: Requirements 4.2, 4.3, 4.4, 4.5**

Property 4: Para cualquier secuencia de donaciones sin certificado, emitir sus certificados en orden asigna Números de certificado únicos, y cada número es el anterior más uno, empezando por el siguiente al último número existente.
**Validates: Requirements 4.6**

Property 5: Para cualquier donación con certificado emitido, pedir su certificado cualquier número de veces devuelve el mismo Número de certificado y la misma fecha de emisión, y la tabla de certificados no aumenta de tamaño.
**Validates: Requirements 4.7**

Property 6: Para cualquier donación con certificado emitido, cualquier intento de cambiar su Donante, su fecha o su importe deja los valores almacenados sin cambios.
**Validates: Requirements 3.4**

Property 7: Para cualquier NIF válido, su representación enmascarada tiene la misma longitud que el original, muestra exactamente sus últimos cuatro caracteres y sustituye el resto por asteriscos.
**Validates: Requirements 6.7**

Property 8: Para cualquier Donante con Donaciones, tras su anonimización ninguno de sus datos personales originales (nombre, apellidos, NIF o domicilio) aparece en su registro, y los importes y fechas de sus Donaciones no cambian.
**Validates: Requirements 6.8**

Property 9: Para cualquier conjunto de Donaciones de un Donante, el total del Certificado Anual de un Ejercicio es igual a la suma de los importes de las Donaciones de ese año. Añadir una Donación de ese año aumenta el total en su importe, y las Donaciones de otros años no modifican el total.
**Validates: Requirements 10.1**

Las propiedades cubren las reglas de validación, la completitud del certificado, la numeración, la idempotencia, la inmutabilidad y las mejoras de enmascarado, anonimización y total anual. Las demás reglas del requisito 5 y los requisitos de accesibilidad y responsive se verifican con pruebas de ejemplo, de integración y comprobaciones automáticas, porque no son propiedades generables de forma útil.

## Open Questions and Assumptions

- **Textos legales y menciones del certificado (4.3, 4.5, 6.x):** los textos son borradores. Deben revisarse con asesoría fiscal y con el artículo 24 de la Ley 49/2002 antes de la demo.
- **Conservación tras anonimizar (6.8):** se supone que los importes y fechas de las donaciones se conservan por obligaciones contables. Debe confirmarse el plazo de conservación.
- **Alta de donantes (supuesto):** lo registra el personal de la Entidad. Un formulario público de autoservicio no forma parte del núcleo.
- **Tipos de deducción y donante recurrente (11.1, 11.2):** se configuran fuera del código, porque cambian con la normativa. El equipo debe fijar los valores vigentes antes de activar el desafío.
- **Formato del Modelo 182 (11.3):** debe seguir el diseño de registro publicado por la AEAT, que hay que consultar antes de implementarlo.
- **Límites de bloqueo y sesión (5.4, 5.8):** 5 intentos, 15 minutos de bloqueo y 30 minutos de inactividad son valores propuestos. Son fáciles de cambiar en la configuración.
