# Requirements Document

## Introduction
Plataforma web local para que una ONG registre su ficha, sus donantes y las donaciones en dinero que recibe, y emita certificados de donación válidos para que cada persona donante se deduzca su aportación en el IRPF según la Ley 49/2002. La aplicación se ejecuta en localhost, guarda los datos en SQLite y no depende de servicios cloud externos.

Los requisitos 1 a 9 forman el núcleo obligatorio. Los requisitos 10 (mejoras) y 11 (desafío) son opcionales y solo puntúan cuando el núcleo funciona. Los requisitos de protección de datos (6), accesibilidad (7) y diseño responsive (8) se aplican a todas las pantallas.

## Glossary
- **Sistema**: La aplicación web de gestión de donaciones, con páginas públicas y un área de administración.
- **Entidad**: La ONG que usa el Sistema y recibe las donaciones.
- **Ficha de la Entidad**: Registro único con los datos de la Entidad: denominación, NIF y acogida al régimen fiscal de la Ley 49/2002.
- **Administrador**: Persona autenticada del personal de la Entidad que gestiona donantes, donaciones y certificados.
- **Donante**: Persona física o jurídica que realiza una Donación.
- **Donante Individual**: Donante que es persona física.
- **Donante Jurídico**: Donante que es persona jurídica (empresa, asociación o fundación).
- **NIF**: Número de identificación fiscal. Para personas físicas es DNI o NIE, y para personas jurídicas es CIF.
- **Donación**: Aportación en dinero de un Donante a la Entidad, con fecha, importe y Forma de pago.
- **Forma de pago**: Medio con el que se realiza una Donación: transferencia bancaria, domiciliación bancaria, tarjeta, Bizum, efectivo o cheque.
- **Certificado de Donación**: Documento imprimible que acredita una Donación individual para la deducción en el IRPF.
- **Número de certificado**: Identificador correlativo y único asignado a cada Certificado de Donación emitido.
- **Certificado Anual**: Documento que agrupa las Donaciones de un Donante en un Ejercicio.
- **Ejercicio**: Año natural fiscal al que pertenecen las Donaciones.
- **Ley 49/2002**: Ley 49/2002, de 23 de diciembre, de régimen fiscal de las entidades sin fines lucrativos y de los incentivos fiscales al mecenazgo.
- **Mecenazgo**: Incentivo fiscal regulado en la Ley 49/2002 para las donaciones a entidades beneficiarias.
- **Donación Periódica**: Donación que se repite con periodicidad mensual, trimestral o anual.
- **Casilla de Aceptación**: Casilla del formulario de alta de Donante, desmarcada por defecto, que el Donante marca para aceptar la Política de Privacidad.
- **Aviso Legal**: Texto que identifica al titular del sitio web, según la LSSI.
- **Política de Privacidad**: Texto que informa sobre el tratamiento de datos personales, según el RGPD y la LOPDGDD.
- **RGPD**: Reglamento (UE) 2016/679, Reglamento General de Protección de Datos.
- **LOPDGDD**: Ley Orgánica 3/2018, de Protección de Datos Personales y garantía de los derechos digitales.
- **LSSI**: Ley 34/2002, de servicios de la sociedad de la información y de comercio electrónico.
- **Simulador IRPF**: Función que estima la deducción en la cuota del IRPF de cada Donación.
- **Modelo 182**: Declaración informativa anual de donativos que presenta la Entidad ante la AEAT.
- **Datos de demostración**: Conjunto de Donantes y Donaciones ficticios que se usa en la demo.
- **WCAG 2.1 AA**: Nivel AA de las Pautas de Accesibilidad para el Contenido Web 2.1.

## Requirements

### Requirement 1: Ficha de la Entidad
**User Story:** Como responsable de la Entidad, quiero registrar la Ficha de la Entidad, para que sus datos fiscales aparezcan en las páginas públicas y en los certificados.

#### Acceptance Criteria
1.1. THE Sistema SHALL almacenar una única Ficha de la Entidad con denominación, NIF y la indicación de si la Entidad está acogida a la Ley 49/2002.

1.2. IF el NIF de la Ficha de la Entidad no supera la validación de NIF, THEN THE Sistema SHALL rechazar el guardado e indicar el campo con error.

1.3. THE Sistema SHALL mostrar la denominación, el NIF y la mención de acogida a la Ley 49/2002 de la Entidad en la página de inicio pública y en cada Certificado de Donación.

### Requirement 2: Alta y mantenimiento de Donantes
**User Story:** Como Administrador, quiero dar de alta a los Donantes con sus datos fiscales, para emitir certificados válidos.

#### Acceptance Criteria
2.1. WHEN el Administrador registra un Donante Individual, THE Sistema SHALL guardar nombre, apellidos, NIF y domicilio fiscal.

2.2. WHEN el Administrador registra un Donante Jurídico, THE Sistema SHALL guardar razón social, NIF y domicilio fiscal.

2.3. IF el NIF introducido no supera la validación de formato y de letra o dígito de control, THEN THE Sistema SHALL rechazar el alta e indicar el campo con error.

2.4. IF ya existe un Donante con el mismo NIF, THEN THE Sistema SHALL rechazar el alta y avisar de que ese NIF ya está registrado.

2.5. WHEN el Administrador modifica los datos de un Donante, THE Sistema SHALL aplicar la validación del criterio 2.3 antes de guardar los cambios.

### Requirement 3: Registro de Donaciones en dinero
**User Story:** Como Administrador, quiero registrar cada Donación en dinero, para llevar el control económico y certificarla después.

#### Acceptance Criteria
3.1. WHEN el Administrador registra una Donación, THE Sistema SHALL guardar el Donante, la fecha, el importe y la Forma de pago.

3.2. IF el importe no es mayor que cero o tiene más de dos decimales, THEN THE Sistema SHALL rechazar la Donación e indicar el campo con error.

3.3. THE Sistema SHALL ofrecer como Forma de pago solo transferencia bancaria, domiciliación bancaria, tarjeta, Bizum, efectivo y cheque.

3.4. IF una Donación ya tiene un Certificado de Donación emitido, THEN THE Sistema SHALL impedir modificar su Donante, su fecha o su importe.

3.5. THE Sistema SHALL mostrar un listado de Donaciones con Donante, fecha, importe y Forma de pago, ordenado por fecha.

### Requirement 4: Certificado de Donación imprimible
**User Story:** Como Administrador, quiero generar un Certificado de Donación imprimible, para entregarlo al Donante y que pueda deducirlo en el IRPF.

#### Acceptance Criteria
4.1. WHEN el Administrador solicita el Certificado de una Donación, THE Sistema SHALL mostrar el Certificado en una página preparada para imprimir.

4.2. WHEN el Sistema genera un Certificado de Donación, THE Sistema SHALL incluir el NIF y los datos de identificación de la persona donante y de la Entidad.

4.3. WHEN el Sistema genera un Certificado de Donación, THE Sistema SHALL incluir la mención de que la Entidad está incluida entre las entidades beneficiarias del mecenazgo según la Ley 49/2002.

4.4. WHEN el Sistema genera un Certificado de Donación, THE Sistema SHALL incluir la fecha y el importe de la Donación.

4.5. WHEN el Sistema genera un Certificado de Donación, THE Sistema SHALL incluir la mención del carácter irrevocable de la Donación.

4.6. WHEN el Sistema emite un Certificado de Donación por primera vez, THE Sistema SHALL asignarle un Número de certificado correlativo y único, y guardar su fecha de emisión.

4.7. WHEN el Administrador solicita de nuevo el Certificado de una Donación ya emitida, THE Sistema SHALL mostrar el mismo Certificado con su Número de certificado original.

4.8. IF la Ficha de la Entidad indica que la Entidad no está acogida a la Ley 49/2002, THEN THE Sistema SHALL no emitir Certificados de Donación y mostrar el motivo.

### Requirement 5: Acceso del Administrador y seguridad
**User Story:** Como Administrador, quiero que solo personal autorizado acceda a los datos de los Donantes, para proteger la información personal.

#### Acceptance Criteria
5.1. THE Sistema SHALL requerir inicio de sesión con usuario y contraseña para acceder al área de administración.

5.2. WHILE no hay una sesión de Administrador iniciada, THE Sistema SHALL redirigir al inicio de sesión cualquier petición a las páginas de gestión.

5.3. THE Sistema SHALL guardar las contraseñas solo como hash con sal calculado mediante un algoritmo de derivación de clave, y nunca en texto claro.

5.4. IF se producen 5 intentos fallidos consecutivos de inicio de sesión en una cuenta, THEN THE Sistema SHALL bloquear esa cuenta durante 15 minutos.

5.5. THE Sistema SHALL leer las credenciales iniciales del Administrador desde variables de entorno o un almacén de secretos local, y nunca desde el código fuente ni desde ficheros versionados.

5.6. THE Sistema SHALL incluir un token antifalsificación de petición entre sitios en cada formulario y validarlo en cada envío.

5.7. THE Sistema SHALL enviar las cabeceras Content-Security-Policy, X-Content-Type-Options y X-Frame-Options en todas las respuestas.

5.8. WHILE el Administrador no realiza ninguna acción durante 30 minutos, THE Sistema SHALL cerrar su sesión.

5.9. WHEN el Administrador da de alta, modifica o anonimiza un Donante, registra una Donación o emite un Certificado de Donación, THE Sistema SHALL guardar en un registro de auditoría la acción, la fecha, el usuario y el identificador del registro afectado, sin guardar contraseñas ni NIF completos.

### Requirement 6: Protección de datos
**User Story:** Como Donante, quiero saber qué datos se tratan y con qué finalidad, para decidir si los facilito.

#### Acceptance Criteria
6.1. THE Sistema SHALL mostrar un enlace al Aviso Legal y un enlace a la Política de Privacidad en todas las páginas.

6.2. WHEN el Sistema muestra un formulario que recoge datos personales, THE Sistema SHALL mostrar la información básica del tratamiento: responsable, finalidad, base jurídica, derechos reconocidos por el RGPD y un enlace a la Política de Privacidad.

6.3. WHEN el Sistema muestra el formulario de alta de un Donante, THE Sistema SHALL mostrar la Casilla de Aceptación sin marcar.

6.4. IF la Casilla de Aceptación no está marcada al enviar el alta de un Donante, THEN THE Sistema SHALL rechazar el alta y mostrar el motivo.

6.5. WHEN el Sistema guarda el alta de un Donante, THE Sistema SHALL registrar la fecha y hora en que se aceptó la Política de Privacidad.

6.6. THE Sistema SHALL recoger solo los datos personales necesarios para registrar Donantes, registrar Donaciones y emitir Certificados de Donación.

6.7. WHERE el enmascarado de datos está habilitado, THE Sistema SHALL mostrar en los listados solo los últimos cuatro caracteres del NIF de cada Donante.

6.8. WHERE la anonimización a petición está habilitada, WHEN el Administrador registra una solicitud de supresión de los datos de un Donante, THE Sistema SHALL sustituir sus datos personales por valores anónimos y conservar los importes y fechas de sus Donaciones.

### Requirement 7: Accesibilidad WCAG 2.1 AA
**User Story:** Como persona usuaria que navega solo con teclado o con lector de pantalla, quiero poder usar todas las funciones, para consultar y gestionar donaciones sin barreras.

#### Acceptance Criteria
7.1. THE Sistema SHALL permitir usar todas sus funciones solo con el teclado.

7.2. THE Sistema SHALL mostrar un indicador de foco visible en cada elemento interactivo.

7.3. THE Sistema SHALL mantener un contraste mínimo de 4,5:1 entre el texto normal y su fondo.

7.4. THE Sistema SHALL asociar a cada campo de formulario una etiqueta visible y accesible para los lectores de pantalla.

7.5. THE Sistema SHALL ofrecer un texto alternativo en cada imagen informativa y un texto vacío en cada imagen decorativa.

7.6. THE Sistema SHALL usar encabezados con jerarquía correcta, sin saltar niveles, y declarar el idioma de cada página.

7.7. WHEN un formulario tiene errores de validación, THE Sistema SHALL describir cada error con texto junto al campo afectado y vincularlo a ese campo.

### Requirement 8: Diseño responsive
**User Story:** Como persona donante que usa el móvil, quiero ver la aplicación completa en pantallas pequeñas, para donar o consultar sin dificultad.

#### Acceptance Criteria
8.1. THE Sistema SHALL mostrar todas sus páginas sin desplazamiento horizontal en anchos de pantalla desde 320 píxeles.

8.2. THE Sistema SHALL mostrar los controles interactivos con un área de pulsación de al menos 44 por 44 píxeles.

8.3. WHERE la vista adaptada de listados está habilitada, WHILE el ancho de pantalla es menor de 768 píxeles, THE Sistema SHALL mostrar cada fila de los listados como un bloque apilado con sus datos etiquetados.

### Requirement 9: Ejecución local y datos de demostración
**User Story:** Como equipo de la hackathon, quiero ejecutar el Sistema en local con datos ficticios, para hacer la demo sin servicios externos.

#### Acceptance Criteria
9.1. THE Sistema SHALL guardar todos sus datos en una base de datos SQLite local.

9.2. THE Sistema SHALL funcionar en localhost sin depender de servicios externos de pago, de correo electrónico ni de almacenamiento en la nube.

9.3. WHEN el equipo ejecuta la carga de datos de demostración, THE Sistema SHALL insertar Donantes y Donaciones ficticios cuyo NIF supera la validación del criterio 2.3.

9.4. THE Sistema SHALL usar solo datos ficticios en los datos de demostración, sin nombres, NIF ni domicilios reales.

### Requirement 10: Mejoras (opcionales)
**User Story:** Como Administrador, quiero certificados anuales, PDF y seguimiento de donaciones periódicas, para atender mejor a los Donantes recurrentes.

#### Acceptance Criteria
10.1. WHERE el Certificado Anual está habilitado, THE Sistema SHALL generar para cada Donante y Ejercicio un Certificado Anual que agrupe sus Donaciones del año natural e indique el importe total.

10.2. WHERE la exportación a PDF está habilitada, THE Sistema SHALL ofrecer los Certificados de Donación y los Certificados Anuales como archivo PDF descargable.

10.3. WHERE las Donaciones Periódicas están habilitadas, THE Sistema SHALL permitir marcar una Donación con periodicidad mensual, trimestral o anual.

10.4. WHERE el histórico por Donante está habilitado, THE Sistema SHALL mostrar en la ficha de cada Donante todas sus Donaciones y Certificados emitidos, ordenados por fecha.

### Requirement 11: Desafío (opcional)
**User Story:** Como Administrador, quiero estimar la deducción de cada Donación y exportar los datos para la AEAT, para cumplir con las obligaciones fiscales de la Entidad.

#### Acceptance Criteria
11.1. WHERE el Simulador IRPF está habilitado, THE Sistema SHALL estimar la deducción de cada Donación aplicando los tipos de deducción configurados para la normativa vigente.

11.2. WHERE el Simulador IRPF está habilitado, WHEN un Donante ha donado en el Ejercicio actual y en el anterior, THE Sistema SHALL marcarlo como Donante recurrente según la definición configurada.

11.3. WHERE la exportación para el Modelo 182 está habilitada, THE Sistema SHALL generar un fichero con las Donaciones del Ejercicio en el formato de registro del Modelo 182 publicado por la AEAT.
