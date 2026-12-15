# Implementation Plan: Sistema de Gestión de Donaciones para ONGs

## Overview
Plan de implementación de la plataforma de donaciones con certificado fiscal, en C# sobre ASP.NET Core (.NET 10), SQLite y EF Core, con alta automática de Donantes, verificación de correo por Enlace de un solo uso y ciclo de vida de la Donación. El orden sigue el briefing: primero el núcleo obligatorio (tareas 1 a 11, que cubren los requisitos 1 a 10), y después las funciones opcionales marcadas con `*`: VIES (12), protección de datos avanzada y responsive de listados (13), mejoras (14) y desafío (15).

## Tasks

- [ ] 1. Preparar la base del proyecto
  - [-] 1.1 Crear la solución .NET 10 con un proyecto Razor Pages y un proyecto de pruebas con xUnit y FsCheck
    _Requirements: 10.1, 10.4_
  - [~] 1.2 Configurar EF Core con SQLite, con la ruta de la base de datos leída de la configuración local
    _Requirements: 10.1_
  - [x] 1.3 Añadir un .gitignore que excluya ficheros de base de datos, secretos y configuración local
    _Requirements: 6.14, 10.1_
  - [~] 1.4 Ligar Kestrel solo a la interfaz local (localhost/127.0.0.1) y activar la redirección a HTTPS
    _Requirements: 10.2, 10.3_

- [ ] 2. Crear los validadores de dominio puros
  - [~] 2.1 Implementar NifValidator para DNI, NIE y CIF, con clasificación del tipo de NIF
    _Requirements: 1.2, 2.3, 2.4_
  - [~] 2.2 Implementar Money.TryParse y Money.Format con importes en céntimos y el límite de 1.000.000 €
    _Requirements: 4.2_
  - [~] 2.3 Escribir la prueba basada en propiedades de NifValidator (Property 1)
    _Requirements: 1.2, 2.3, 2.4_
  - [~] 2.4 Escribir la prueba basada en propiedades de Money (Property 2)
    _Requirements: 4.2_
  - [~] 2.5 Checkpoint: las pruebas de validación de NIF e importes pasan
    _Requirements: 1.2, 2.3, 4.2_

- [ ] 3. Crear el modelo de datos y las migraciones
  - [~] 3.1 Definir las entidades EntityProfile, ApplicationUser, Donor, VerificationLink, Donation, Certificate, AuditEntry y DemoMessage, y el DbContext
    _Requirements: 1.1, 2.1, 2.2, 2.7, 3.2, 4.1, 5.9, 6.17_
  - [~] 3.2 Crear la migración inicial con las tablas de dominio y de Identity, claves únicas, restricciones CHECK e índices
    _Requirements: 2.5, 4.2, 5.9_
  - [~] 3.3 Añadir los disparadores SQLite que impiden modificar y borrar Donaciones con Certificado emitido
    _Requirements: 4.10_

- [ ] 4. Configurar la autenticación, los roles y la seguridad base
  - [~] 4.1 Implementar el IPasswordHasher con scrypt (N=2^17, r=8, p=1), sal aleatoria por Cuenta y límite de hashes concurrentes
    _Requirements: 6.3_
  - [~] 4.2 Configurar ASP.NET Core Identity con los roles Administrador y Donante, bloqueo de 5 intentos durante 15 minutos y política de contraseña de 12 a 128 caracteres
    _Requirements: 2.6, 6.1, 6.4_
  - [~] 4.3 Configurar la cookie de sesión (HttpOnly, SameSite, Secure fuera de HTTP local), el cierre por 30 minutos de inactividad y la regeneración del identificador de sesión al iniciar sesión
    _Requirements: 6.6, 6.9, 6.13_
  - [~] 4.4 Aplicar las cabeceras de seguridad, Cache-Control no-store en páginas privadas, el token antifalsificación y la codificación de salida
    _Requirements: 6.10, 6.11, 6.12, 6.16_
  - [~] 4.5 Configurar el limitador de peticiones por Dirección de origen para registro, reenvío de verificación e inicio de sesión
    _Requirements: 2.8, 3.8, 6.15_
  - [~] 4.6 Crear el Administrador inicial y el secreto de sesión desde variables de entorno en el primer arranque
    _Requirements: 6.14_
  - [~] 4.7 Implementar el inicio y el cierre de sesión con mensaje de error genérico
    _Requirements: 6.1, 6.5_
  - [~] 4.8 Proteger las áreas /admin y /donante por rol, redirigir al acceso sin sesión y denegar con 403 al Donante en /admin
    _Requirements: 6.2, 6.8_
  - [~] 4.9 Checkpoint: la base de datos se crea y el inicio de sesión con roles funciona en local
    _Requirements: 6.1, 10.1_

- [ ] 5. Implementar el registro automático y la verificación de Donantes
  - [~] 5.1 Implementar IDonorRegistrationService: crear Cuenta de rol Donante y Donante en estado Pendiente para Individual y Jurídico, con validación de NIF, correspondencia con el tipo y control de duplicados con mensaje genérico
    _Requirements: 2.1, 2.2, 2.3, 2.4, 2.5, 2.7_
  - [~] 5.2 Crear el formulario de registro con la información básica del tratamiento, la Casilla de Aceptación desmarcada, y guardar la fecha de aceptación y la versión de la Política
    _Requirements: 7.2, 7.3, 7.5, 7.6_
  - [~] 5.3 Rechazar el registro cuando la Casilla de Aceptación no está marcada, mostrando el motivo en la página
    _Requirements: 7.4_
  - [~] 5.4 Implementar IVerificationService: emitir un Enlace de verificación de un solo uso guardando solo el resumen del token, con caducidad de 24 horas e invalidación de los anteriores
    _Requirements: 3.1, 3.2, 3.3, 3.7_
  - [~] 5.5 Implementar la página de verificación: GET muestra la confirmación sin cambiar el estado, POST confirma e invalida, y los enlaces caducados, usados o inexistentes comparten mensaje
    _Requirements: 3.4, 3.5, 3.6_
  - [~] 5.6 Impedir que un Donante Pendiente declare Donaciones u obtenga Certificados y permitir solicitar un nuevo Enlace de verificación
    _Requirements: 3.7, 3.14_
  - [~] 5.7 Escribir la prueba basada en propiedades del ciclo de vida del Enlace de verificación (Property 4)
    _Requirements: 3.2, 3.3, 3.4, 3.5, 3.6, 3.7_
  - [~] 5.8 Implementar el Buzón de demostración que recibe los mensajes en Modo demostración y no se expone fuera de él
    _Requirements: 3.9, 3.10_
  - [~] 5.9 Permitir al Donante modificar su domicilio fiscal e impedir que cambie su NIF, su tipo y su nombre o razón social
    _Requirements: 2.9, 2.10_
  - [~] 5.10 Registrar en el Registro de auditoría el alta de Donante y la verificación del correo, sin NIF completo ni tokens
    _Requirements: 6.17, 6.18_
  - [~] 5.11 Checkpoint: el registro, la verificación por el Buzón y el acceso del Donante funcionan
    _Requirements: 2.1, 3.5_

- [ ] 6. Implementar la Ficha de la Entidad y las páginas públicas
  - [~] 6.1 Implementar IEntityProfileService y la página /admin/ficha con validación de NIF, de campos obligatorios y del formato del correo
    _Requirements: 1.1, 1.2, 1.3_
  - [~] 6.2 Crear la página de inicio pública con la denominación, la misión, el correo de contacto y la mención de la Ley 49/2002
    _Requirements: 1.4_
  - [~] 6.3 Crear el layout común con los enlaces al Aviso Legal y a la Política de Privacidad en todas las páginas, marcados como borrador orientativo
    _Requirements: 7.1, 7.7_

- [ ] 7. Registrar y gestionar Donaciones en dinero
  - [~] 7.1 Implementar IDonationService con el estado inicial según el Modo demostración: Pendiente fuera de demo, Confirmada y Pago simulado en demo, y Confirmada cuando la registra el Administrador
    _Requirements: 3.14, 4.1, 4.8, 4.9_
  - [~] 7.2 Validar en la declaración el importe, la fecha no futura y la Forma de pago de la lista cerrada
    _Requirements: 4.2, 4.3, 4.4_
  - [~] 7.3 Escribir la prueba basada en propiedades de la Forma de pago y la fecha (Property 3)
    _Requirements: 4.3, 4.4_
  - [~] 7.4 Implementar la confirmación y el rechazo por el Administrador solo desde el estado Pendiente, registrando quién y cuándo y la acción en auditoría
    _Requirements: 4.5, 4.6, 4.7, 6.17_
  - [~] 7.5 Escribir la prueba basada en propiedades del ciclo de vida de la Donación (Property 5)
    _Requirements: 4.1, 4.5, 4.6, 4.7, 4.8, 4.9_
  - [~] 7.6 Bloquear en el servicio la modificación de una Donación con Certificado emitido, traduciendo el error del disparador a un mensaje comprensible
    _Requirements: 4.10_
  - [~] 7.7 Escribir la prueba basada en propiedades de inmutabilidad de la Donación (Property 10)
    _Requirements: 4.10_
  - [~] 7.8 Crear los listados de Donaciones ordenados por fecha descendente para el Donante y el Administrador
    _Requirements: 4.11_

- [ ] 8. Emitir el Certificado de Donación
  - [~] 8.1 Implementar CertificateBuilder con el NIF, el nombre y el domicilio del Donante y de la Entidad, el destino tomado de la Ficha, la fecha, el importe, las menciones de mecenazgo e irrevocabilidad y la leyenda de demostración
    _Requirements: 5.4, 5.5, 5.6, 5.7, 5.8, 5.11_
  - [~] 8.2 Escribir la prueba basada en propiedades de contenido del Certificado (Property 7)
    _Requirements: 5.4, 5.5, 5.6, 5.7, 5.8, 5.11_
  - [~] 8.3 Implementar la elegibilidad del Certificado: solo Donación Confirmada de Donante Verificado y Entidad acogida a la Ley 49/2002, con el motivo cuando no procede
    _Requirements: 5.1, 5.2, 5.3_
  - [~] 8.4 Escribir la prueba basada en propiedades de elegibilidad del Certificado (Property 6)
    _Requirements: 3.14, 5.1, 5.2, 5.3_
  - [~] 8.5 Implementar la emisión con Número correlativo único dentro de una única transacción y la auditoría de la emisión
    _Requirements: 5.9, 6.17_
  - [~] 8.6 Escribir la prueba basada en propiedades de numeración de Certificados (Property 8)
    _Requirements: 5.9_
  - [~] 8.7 Implementar la reemisión idempotente que devuelve el Certificado ya emitido con su Número original
    _Requirements: 5.10_
  - [~] 8.8 Escribir la prueba basada en propiedades de idempotencia de la emisión (Property 9)
    _Requirements: 5.10_
  - [~] 8.9 Crear la página imprimible del Certificado con hoja de estilos de impresión, para el Donante titular y el Administrador
    _Requirements: 5.1, 5.11_
  - [~] 8.10 Checkpoint: el flujo de donación y certificado pasa sus pruebas
    _Requirements: 4.5, 5.1_

- [ ] 9. Controlar el acceso entre Donantes y la auditoría
  - [~] 9.1 Implementar el aislamiento entre Donantes respondiendo como si el recurso no existiera al acceso a Donaciones, Certificados o datos de otro Donante
    _Requirements: 6.7_
  - [~] 9.2 Escribir la prueba basada en propiedades de aislamiento entre Donantes (Property 11)
    _Requirements: 6.7_
  - [~] 9.3 Crear la página de auditoría del Administrador y comprobar que el registro no guarda contraseñas, tokens ni NIF completos
    _Requirements: 6.17, 6.18_

- [ ] 10. Aplicar la accesibilidad y el diseño responsive
  - [~] 10.1 Aplicar la estructura semántica: idioma de la página, una sola h1, encabezados sin saltos, regiones, enlace para saltar al contenido, etiquetas de formulario y textos alternativos de imágenes
    _Requirements: 8.1, 8.4, 8.5, 8.6_
  - [~] 10.2 Aplicar el foco visible, el contraste mínimo de 4,5:1 y la ampliación del texto al 200 % sin pérdida de contenido
    _Requirements: 8.2, 8.3, 8.9_
  - [~] 10.3 Mostrar los errores de formulario como texto vinculado a su campo y los resultados de las acciones en una región anunciada sin mover el foco
    _Requirements: 8.7, 8.8_
  - [~] 10.4 Aplicar el diseño mobile-first sin desplazamiento horizontal desde 320 píxeles y áreas de pulsación de al menos 44 píxeles
    _Requirements: 9.1, 9.2_
  - [~] 10.5 Ejecutar el analizador de accesibilidad (axe) sobre las páginas públicas, de Donante y de administración, y corregir las incidencias
    _Requirements: 8.1, 8.2, 8.3_
  - [~] 10.6 Comprobar con Playwright una ventana de 320 píxeles sin desplazamiento horizontal y los controles menores de 44 píxeles
    _Requirements: 9.1, 9.2_

- [ ] 11. Demostración e integración del núcleo
  - [~] 11.1 Implementar el comando seed-demo que crea un Administrador, Donantes Verificados y Donaciones Confirmadas con NIF válidos y contraseñas aleatorias mostradas una sola vez
    _Requirements: 10.5, 10.6_
  - [~] 11.2 Documentar y dejar operativo el comando de arranque que sirve la aplicación en localhost sin servicios externos
    _Requirements: 10.2, 10.4_
  - [~] 11.3 Escribir las pruebas de integración del flujo completo: registro, verificación, declaración, confirmación y certificado imprimible
    _Requirements: 2.1, 3.5, 4.1, 4.5, 5.1_
  - [~] 11.4 Escribir las pruebas de integración de seguridad: acceso por rol, aislamiento entre Donantes, bloqueo tras 5 intentos, límites por IP, cabeceras y token antifalsificación
    _Requirements: 6.2, 6.4, 6.7, 6.8, 6.11, 6.15_
  - [~] 11.5 Checkpoint: el núcleo obligatorio funciona en local con datos de demostración
    _Requirements: 10.4, 10.5_

- [ ]* 12. Implementar la verificación opcional con VIES
  - [ ]* 12.1 Implementar IViesClient opcional, desactivado por defecto, con tiempo de espera de 5 segundos y resultado Confirmado, No consta o No disponible, usado solo como información adicional
    _Requirements: 3.11, 3.12, 3.13_
  - [ ]* 12.2 Indicar en la información básica del registro que el NIF de los Donantes Jurídicos se consulta en VIES cuando la consulta está habilitada
    _Requirements: 7.8_

- [ ]* 13. Implementar la protección de datos avanzada y el responsive de listados
  - [ ]* 13.1 Enmascarar el NIF en los listados mostrando solo los cuatro últimos caracteres
    _Requirements: 7.9_
  - [ ]* 13.2 Escribir la prueba basada en propiedades del enmascarado del NIF (Property 12)
    _Requirements: 7.9_
  - [ ]* 13.3 Permitir al Donante consultar sus datos y descargarlos en formato JSON
    _Requirements: 7.10_
  - [ ]* 13.4 Implementar la supresión de datos propios: borrar al Donante sin Donaciones Confirmadas y desactivar la Cuenta conservando lo mínimo fiscal cuando las tiene, con auditoría
    _Requirements: 7.11, 7.12, 6.17_
  - [ ]* 13.5 Escribir la prueba basada en propiedades de supresión y conservación fiscal (Property 13)
    _Requirements: 7.11, 7.12_
  - [ ]* 13.6 Mostrar cada fila de los listados como un bloque apilado con sus datos etiquetados por debajo de 768 píxeles
    _Requirements: 9.3_

- [ ]* 14. Implementar las mejoras
  - [ ]* 14.1 Calcular el Certificado Anual por Donante y Ejercicio agrupando sus Donaciones Confirmadas con el importe total
    _Requirements: 11.1_
  - [ ]* 14.2 Escribir la prueba basada en propiedades del total anual (Property 14)
    _Requirements: 11.1_
  - [ ]* 14.3 Exportar los Certificados individuales y anuales a PDF con QuestPDF
    _Requirements: 11.2_
  - [ ]* 14.4 Marcar las Donaciones con periodicidad mensual, trimestral o anual
    _Requirements: 11.3_
  - [ ]* 14.5 Mostrar el histórico de Donaciones y Certificados emitidos en la ficha del Donante, ordenado por fecha
    _Requirements: 11.4_
  - [ ]* 14.6 Mostrar el cuadro de mando de impacto: al Administrador el total por mes y el número de Donantes, y al Donante el total de sus Donaciones Confirmadas
    _Requirements: 11.5_

- [ ]* 15. Implementar el desafío
  - [ ]* 15.1 Implementar el Simulador IRPF con el 80 % a los primeros 250 € y el 40 % al resto, con tramos y porcentajes configurables
    _Requirements: 12.1_
  - [ ]* 15.2 Marcar a los Donantes recurrentes según la definición configurada
    _Requirements: 12.2_
  - [ ]* 15.3 Aplicar el 45 % en lugar del 40 % a la parte que supera los 250 € para los Donantes recurrentes
    _Requirements: 12.3_
  - [ ]* 15.4 Escribir la prueba basada en propiedades del cálculo del IRPF (Property 15)
    _Requirements: 12.1, 12.3_
  - [ ]* 15.5 Generar el fichero del Modelo 182 con el formato de registro publicado por la AEAT
    _Requirements: 12.4_

## Notes
- Requisito previo: el SDK de .NET 10 está instalado y es obligatorio para compilar y ejecutar el proyecto.
- La tarea 1.3 ya está hecha: el `.gitignore` de la raíz excluye bases de datos, secretos y configuración local.
- Las tareas 1 a 11 forman el núcleo obligatorio (requisitos 1 a 10). Las tareas 12 a 15 son opcionales y solo se empiezan cuando el núcleo pasa sus pruebas.
- Las pruebas basadas en propiedades, las pruebas de integración y las comprobaciones con axe y Playwright de las tareas 1 a 11 son obligatorias. Solo son opcionales las tareas marcadas con `*` (12 a 15): VIES, protección de datos avanzada, responsive de listados, mejoras y desafío.
- La verificación de correo usa el Buzón de demostración; no hay SMTP ni servicios externos. VIES es opcional y está desactivado por defecto.
- El hash de contraseñas usa scrypt mediante BouncyCastle.Cryptography. Cada hash consume unos 128 MiB, así que se limita el número de hashes concurrentes.
- Cada prueba basada en propiedades referencia su propiedad de `design.md` y usa como mínimo 100 casos. El tiempo se controla con un TimeProvider fijo.
- El README, las reglas de steering, las skills y el guion del pitch son entregables del reto, pero no son tareas de código y no aparecen en este plan.

## Task Dependency Graph

```json
{
  "waves": [
    { "id": 0, "tasks": ["1.1", "1.3"] },
    { "id": 1, "tasks": ["1.2", "1.4", "2.1", "2.2"] },
    { "id": 2, "tasks": ["2.3", "2.4"] },
    { "id": 3, "tasks": ["2.5"] },
    { "id": 4, "tasks": ["3.1"] },
    { "id": 5, "tasks": ["3.2"] },
    { "id": 6, "tasks": ["3.3"] },
    { "id": 7, "tasks": ["4.1"] },
    { "id": 8, "tasks": ["4.2"] },
    { "id": 9, "tasks": ["4.3"] },
    { "id": 10, "tasks": ["4.4"] },
    { "id": 11, "tasks": ["4.5"] },
    { "id": 12, "tasks": ["4.6"] },
    { "id": 13, "tasks": ["4.7", "4.8"] },
    { "id": 14, "tasks": ["4.9"] },
    { "id": 15, "tasks": ["5.1", "6.1", "6.2", "6.3"] },
    { "id": 16, "tasks": ["5.2", "5.4", "5.8"] },
    { "id": 17, "tasks": ["5.3", "5.5", "5.9"] },
    { "id": 18, "tasks": ["5.6"] },
    { "id": 19, "tasks": ["5.7", "5.10"] },
    { "id": 20, "tasks": ["5.11"] },
    { "id": 21, "tasks": ["7.1"] },
    { "id": 22, "tasks": ["7.2"] },
    { "id": 23, "tasks": ["7.3", "7.4"] },
    { "id": 24, "tasks": ["7.5", "7.6"] },
    { "id": 25, "tasks": ["7.7", "7.8"] },
    { "id": 26, "tasks": ["8.1"] },
    { "id": 27, "tasks": ["8.2", "8.3"] },
    { "id": 28, "tasks": ["8.4", "8.5"] },
    { "id": 29, "tasks": ["8.6", "8.7"] },
    { "id": 30, "tasks": ["8.8", "8.9"] },
    { "id": 31, "tasks": ["8.10"] },
    { "id": 32, "tasks": ["9.1", "9.3"] },
    { "id": 33, "tasks": ["9.2"] },
    { "id": 34, "tasks": ["10.1"] },
    { "id": 35, "tasks": ["10.2"] },
    { "id": 36, "tasks": ["10.3"] },
    { "id": 37, "tasks": ["10.4"] },
    { "id": 38, "tasks": ["10.5", "10.6"] },
    { "id": 39, "tasks": ["11.1", "11.2"] },
    { "id": 40, "tasks": ["11.3", "11.4"] },
    { "id": 41, "tasks": ["11.5"] },
    { "id": 42, "tasks": ["12.1", "12.2"] },
    { "id": 43, "tasks": ["13.1", "13.3", "13.4"] },
    { "id": 44, "tasks": ["13.2", "13.5", "13.6"] },
    { "id": 45, "tasks": ["14.1", "14.3", "14.4", "14.5", "14.6"] },
    { "id": 46, "tasks": ["14.2"] },
    { "id": 47, "tasks": ["15.1", "15.2", "15.5"] },
    { "id": 48, "tasks": ["15.3"] },
    { "id": 49, "tasks": ["15.4"] }
  ]
}
```
