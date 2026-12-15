# Implementation Plan: Sistema de Gestión de Donaciones para ONGs

## Overview
Plan de implementación de la plataforma de donaciones con certificado fiscal, en C# sobre ASP.NET Core (.NET 10), SQLite y EF Core. El orden sigue el briefing: primero el núcleo obligatorio (tareas 1 a 9), después las comprobaciones de accesibilidad y responsive (tarea 10), y por último las mejoras (tarea 11) y el desafío (tarea 12), que son opcionales y van marcados con `*`.

## Tasks

- [ ] 1. Preparar la base del proyecto
  - [ ] 1.1 Crear la solución .NET 10 con un proyecto Razor Pages y un proyecto de pruebas con xUnit y FsCheck
    _Requirements: 9.1, 9.2_
  - [ ] 1.2 Configurar EF Core con SQLite, con la ruta de la base de datos leída de la configuración local
    _Requirements: 5.5, 9.1_
  - [ ] 1.3 Añadir un .gitignore que excluya ficheros de base de datos, secretos y configuración local
    _Requirements: 5.5_

- [ ] 2. Crear los validadores de dominio puros
  - [ ] 2.1 Implementar NifValidator para DNI, NIE y CIF
    _Requirements: 1.2, 2.3_
  - [ ] 2.2 Implementar Money.TryParse y Money.Format con importes en céntimos
    _Requirements: 3.2_
  - [ ] 2.3 Escribir la prueba basada en propiedades de NifValidator (Property 1)
    _Requirements: 1.2, 2.3, 2.5, 9.3_
  - [ ] 2.4 Escribir la prueba basada en propiedades de Money (Property 2)
    _Requirements: 3.2_
  - [ ] 2.5 Checkpoint: las pruebas de validación de NIF e importes pasan
    _Requirements: 1.2, 2.3, 3.2_

- [ ] 3. Crear el modelo de datos y la autenticación
  - [ ] 3.1 Definir las entidades EntityProfile, Donor, Donation, Certificate y AuditEntry, y el DbContext
    _Requirements: 1.1, 2.1, 2.2, 3.1, 4.6, 5.9_
  - [ ] 3.2 Crear la migración inicial con las tablas de dominio y de Identity, claves únicas, restricciones CHECK e índices
    _Requirements: 2.4, 3.2, 4.6_
  - [ ] 3.3 Añadir los disparadores SQLite que impiden modificar y borrar donaciones con certificado emitido
    _Requirements: 3.4_
  - [ ] 3.4 Configurar ASP.NET Core Identity con bloqueo de 5 intentos fallidos durante 15 minutos y contraseñas con hash
    _Requirements: 5.1, 5.3, 5.4_
  - [ ] 3.5 Crear el Administrador inicial a partir de variables de entorno en el primer arranque
    _Requirements: 5.5_
  - [ ] 3.6 Checkpoint: la base de datos se crea y el inicio de sesión funciona en local
    _Requirements: 5.1, 9.1_

- [ ] 4. Implementar la Ficha de la Entidad y las páginas públicas
  - [ ] 4.1 Implementar IEntityProfileService y la página /admin/ficha con validación de NIF
    _Requirements: 1.1, 1.2_
  - [ ] 4.2 Crear la página de inicio pública con denominación, NIF y mención de la Ley 49/2002
    _Requirements: 1.3_
  - [ ] 4.3 Crear el layout común con enlaces al Aviso Legal y a la Política de Privacidad, y las páginas legales marcadas como borrador orientativo
    _Requirements: 6.1_

- [ ] 5. Gestionar Donantes y el alta con consentimiento
  - [ ] 5.1 Implementar IDonorService para el alta de Donantes Individuales y Jurídicos, con validación de NIF y control de duplicados
    _Requirements: 2.1, 2.2, 2.3, 2.4_
  - [ ] 5.2 Validar el NIF antes de guardar los cambios en la modificación de Donantes
    _Requirements: 2.5_
  - [ ] 5.3 Crear el formulario de alta con información básica del tratamiento, Casilla de Aceptación desmarcada y fecha de aceptación
    _Requirements: 6.2, 6.3, 6.5, 6.6_
  - [ ] 5.4 Rechazar el alta cuando la Casilla de Aceptación no está marcada, mostrando el motivo en la página
    _Requirements: 6.4_
  - [ ] 5.5 Registrar en el registro de auditoría las altas y modificaciones de Donantes
    _Requirements: 5.9_
  - [ ] 5.6 Crear el listado y la página de edición de Donantes en el área de administración
    _Requirements: 2.5_

- [ ] 6. Registrar Donaciones en dinero
  - [ ] 6.1 Implementar IDonationService para registrar Donaciones con donante, fecha, importe y Forma de pago, y registrar la acción en auditoría
    _Requirements: 3.1, 3.2, 3.3, 5.9_
  - [ ] 6.2 Crear el listado de Donaciones ordenado por fecha
    _Requirements: 3.5_
  - [ ] 6.3 Bloquear en el servicio la modificación de una Donación con certificado emitido, con mensaje de error
    _Requirements: 3.4_
  - [ ] 6.4 Escribir la prueba basada en propiedades de inmutabilidad de Donaciones (Property 6)
    _Requirements: 3.4_

- [ ] 7. Emitir el Certificado de Donación
  - [ ] 7.1 Implementar CertificateBuilder con los datos obligatorios y las menciones de mecenazgo e irrevocabilidad de CertificateTexts
    _Requirements: 4.2, 4.3, 4.4, 4.5_
  - [ ] 7.2 Escribir la prueba basada en propiedades de completitud del certificado (Property 3)
    _Requirements: 4.2, 4.3, 4.4, 4.5_
  - [ ] 7.3 Implementar la emisión del certificado con número correlativo dentro de una única transacción
    _Requirements: 4.6, 5.9_
  - [ ] 7.4 Escribir la prueba basada en propiedades de numeración de certificados (Property 4)
    _Requirements: 4.6_
  - [ ] 7.5 Implementar la reemisión idempotente que devuelve el certificado ya emitido
    _Requirements: 4.7_
  - [ ] 7.6 Escribir la prueba basada en propiedades de idempotencia de la emisión (Property 5)
    _Requirements: 4.7_
  - [ ] 7.7 Bloquear la emisión y mostrar el motivo cuando la Entidad no está acogida a la Ley 49/2002
    _Requirements: 4.8_
  - [ ] 7.8 Crear la página imprimible del certificado con hoja de estilos de impresión
    _Requirements: 1.3, 4.1_
  - [ ] 7.9 Checkpoint: el flujo de donación y certificado pasa sus pruebas
    _Requirements: 3.4, 4.1, 4.8_

- [ ] 8. Reforzar la seguridad y la accesibilidad de la interfaz
  - [ ] 8.1 Proteger el área de administración y redirigir al inicio de sesión cuando no hay sesión activa
    _Requirements: 5.1, 5.2_
  - [ ] 8.2 Configurar cookies seguras y cierre de sesión tras 30 minutos de inactividad
    _Requirements: 5.8_
  - [ ] 8.3 Aplicar el token antifalsificación en los formularios y las cabeceras de seguridad en todas las respuestas
    _Requirements: 5.6, 5.7_
  - [ ] 8.4 Aplicar foco visible, contraste mínimo de 4,5:1 y un enlace para saltar al contenido
    _Requirements: 7.1, 7.2, 7.3_
  - [ ] 8.5 Revisar las etiquetas de formulario, los textos alternativos, los encabezados y el idioma de cada página
    _Requirements: 7.4, 7.5, 7.6_
  - [ ] 8.6 Mostrar los errores de formulario como texto vinculado a su campo
    _Requirements: 7.7_
  - [ ] 8.7 Aplicar diseño mobile-first sin desplazamiento horizontal desde 320 píxeles y áreas de pulsación de 44 píxeles
    _Requirements: 8.1, 8.2_

- [ ] 9. Demostración e integración del núcleo
  - [ ] 9.1 Implementar la carga de datos de demostración con Donantes y Donaciones ficticios cuyo NIF es válido
    _Requirements: 9.3, 9.4_
  - [ ] 9.2 Escribir las pruebas de integración del flujo completo: alta, donación y certificado imprimible
    _Requirements: 2.1, 2.2, 3.1, 4.1, 4.2, 4.3, 4.4, 4.5_
  - [ ] 9.3 Escribir las pruebas de integración de seguridad: acceso protegido, bloqueo tras 5 intentos y token antifalsificación
    _Requirements: 5.1, 5.2, 5.4, 5.6_
  - [ ] 9.4 Checkpoint: el núcleo obligatorio funciona en local con datos de demostración
    _Requirements: 1.3, 9.1, 9.3_

- [ ] 10. Comprobar la accesibilidad y el diseño responsive
  - [ ] 10.1 Ejecutar el analizador de accesibilidad sobre las páginas públicas y de administración, y corregir las incidencias
    _Requirements: 7.1, 7.2, 7.3, 7.4, 7.5, 7.6_
  - [ ] 10.2 Comprobar con Playwright una ventana de 320 píxeles sin desplazamiento horizontal, y corregir los controles menores de 44 píxeles
    _Requirements: 8.1, 8.2_

- [ ]* 11. Implementar las mejoras (opcionales)
  - [ ]* 11.1 Calcular el Certificado Anual por Donante y Ejercicio
    _Requirements: 10.1_
  - [ ]* 11.2 Escribir la prueba basada en propiedades del total anual (Property 9)
    _Requirements: 10.1_
  - [ ]* 11.3 Exportar los certificados individuales y anuales a PDF con QuestPDF
    _Requirements: 10.2_
  - [ ]* 11.4 Marcar Donaciones periódicas con periodicidad mensual, trimestral o anual
    _Requirements: 10.3_
  - [ ]* 11.5 Mostrar el histórico de donaciones y certificados en la ficha del Donante
    _Requirements: 10.4_
  - [ ]* 11.6 Enmascarar el NIF en los listados de Donantes
    _Requirements: 6.7_
  - [ ]* 11.7 Escribir la prueba basada en propiedades del enmascarado (Property 7)
    _Requirements: 6.7_
  - [ ]* 11.8 Anonimizar los datos de un Donante a petición, conservando importes y fechas de sus Donaciones
    _Requirements: 6.8_
  - [ ]* 11.9 Escribir la prueba basada en propiedades de la anonimización (Property 8)
    _Requirements: 6.8_
  - [ ]* 11.10 Mostrar los listados como bloques apilados con etiquetas por debajo de 768 píxeles
    _Requirements: 8.3_

- [ ]* 12. Implementar el desafío (opcional)
  - [ ]* 12.1 Implementar el Simulador IRPF con tipos de deducción configurables
    _Requirements: 11.1_
  - [ ]* 12.2 Marcar a los Donantes recurrentes según la definición configurada
    _Requirements: 11.2_
  - [ ]* 12.3 Generar el fichero del Modelo 182 con el formato de registro publicado por la AEAT
    _Requirements: 11.3_

## Notes
- Requisito previo: instalar el SDK de .NET 10. El equipo solo tiene instalados los SDK 8 y 9, y el 9 ya no recibe parches de seguridad.
- Las tareas de la 1 a la 9 forman el núcleo obligatorio. Las mejoras (11) y el desafío (12) solo se empiezan cuando el núcleo pasa sus pruebas.
- La pasarela de pago, el envío de correos y el portal de autoservicio para donantes quedan fuera de este plan.
- Los datos de demostración deben ser ficticios, sin nombres, NIF ni domicilios reales.
- El README, las reglas de steering, las skills y el guion del pitch son entregables del reto, pero no son tareas de código y no aparecen en este plan.

## Task Dependency Graph

```json
{
"waves": [
  { "id": 0, "tasks": ["1.1", "1.3"] },
  { "id": 1, "tasks": ["1.2", "2.1", "2.2"] },
  { "id": 2, "tasks": ["2.3", "2.4", "3.1", "4.3"] },
  { "id": 3, "tasks": ["2.5"] },
  { "id": 4, "tasks": ["3.2"] },
  { "id": 5, "tasks": ["3.3", "3.4"] },
  { "id": 6, "tasks": ["3.5"] },
  { "id": 7, "tasks": ["3.6"] },
  { "id": 8, "tasks": ["4.1"] },
  { "id": 9, "tasks": ["4.2"] },
  { "id": 10, "tasks": ["5.1"] },
  { "id": 11, "tasks": ["5.2", "5.3", "5.5", "5.6"] },
  { "id": 12, "tasks": ["5.4", "6.1"] },
  { "id": 13, "tasks": ["6.2", "6.3", "7.1"] },
  { "id": 14, "tasks": ["6.4", "7.2", "7.3"] },
  { "id": 15, "tasks": ["7.4", "7.5", "7.7", "7.8"] },
  { "id": 16, "tasks": ["7.6"] },
  { "id": 17, "tasks": ["7.9"] },
  { "id": 18, "tasks": ["8.1", "8.2", "8.3", "8.4", "8.5", "8.6", "8.7"] },
  { "id": 19, "tasks": ["9.1", "9.2", "9.3"] },
  { "id": 20, "tasks": ["9.4"] },
  { "id": 21, "tasks": ["10.1", "10.2"] },
  { "id": 22, "tasks": ["11.1", "11.4", "11.5", "11.6", "11.8", "11.10"] },
  { "id": 23, "tasks": ["11.2", "11.3", "11.7", "11.9"] },
  { "id": 24, "tasks": ["12.1", "12.2", "12.3"] }
]
}
```
