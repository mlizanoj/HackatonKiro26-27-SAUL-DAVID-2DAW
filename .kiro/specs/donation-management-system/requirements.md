# Requirements Document

## Introduction
Plataforma web local para que una ONG gestione sus donaciones en dinero y emita certificados válidos para que cada persona donante se deduzca su aportación en el IRPF según la Ley 49/2002. El recorrido sigue el briefing del reto: la persona donante se registra y dona, y descarga su certificado, mientras la ONG recibe y gestiona las donaciones.

El registro de donantes es automático. Cada persona se da de alta sola y el Sistema comprueba su identidad de forma automática con las comprobaciones gratuitas que existen: validez formal del NIF, confirmación del correo electrónico y, de forma opcional, la consulta a VIES para empresas. Ninguna de ellas prueba que el nombre coincida con el NIF, porque esa comprobación solo la ofrece la AEAT con certificado electrónico. Esta limitación consta en el diseño.

La aplicación se ejecuta en localhost, guarda los datos en SQLite y no necesita servicios cloud. Los requisitos 1 a 10 forman el núcleo obligatorio. Los requisitos 11 (mejoras) y 12 (desafío) son opcionales y solo puntúan cuando el núcleo funciona. Los requisitos de protección de datos (7), accesibilidad (8) y diseño responsive (9) se aplican a todas las pantallas.

## Glossary
- **Sistema**: La aplicación web de gestión de donaciones, con páginas públicas, un área privada para Donantes y un área de administración.
- **Entidad**: La ONG que usa el Sistema y recibe las Donaciones.
- **Ficha de la Entidad**: Registro único con los datos de la Entidad: denominación, NIF, domicilio, misión, correo de contacto y acogida al régimen fiscal de la Ley 49/2002.
- **Visitante**: Persona que usa las páginas públicas sin haber iniciado sesión.
- **Administrador**: Persona del personal de la Entidad con una Cuenta de rol administrador.
- **Cuenta**: Registro de acceso con correo electrónico, contraseña y rol (Donante o Administrador).
- **Donante**: Persona física o jurídica con una Cuenta de rol donante que realiza Donaciones.
- **Donante Individual**: Donante que es persona física.
- **Donante Jurídico**: Donante que es persona jurídica (empresa, asociación o fundación).
- **NIF**: Número de identificación fiscal. Para personas físicas es DNI o NIE y para personas jurídicas es CIF.
- **Estado de verificación**: Estado de un Donante, que es Pendiente o Verificado. Un Donante pasa a Verificado cuando confirma su correo electrónico.
- **Enlace de verificación**: Dirección de un solo uso, enviada al correo del Donante, que permite confirmar su correo electrónico.
- **Buzón de demostración**: Página local que muestra los mensajes que el Sistema enviaría por correo, sin enviar correo real.
- **Modo demostración**: Modo de ejecución, activado por configuración, en el que los mensajes se entregan en el Buzón de demostración y los pagos se simulan.
- **VIES**: Servicio gratuito de la Comisión Europea que indica si un número de IVA intracomunitario existe.
- **Dirección de origen**: Dirección IP desde la que llega una petición al Sistema.
- **Donación**: Aportación en dinero de un Donante a la Entidad, con fecha, importe y Forma de pago.
- **Estado de la Donación**: Estado de una Donación, que es Pendiente, Confirmada o Rechazada.
- **Forma de pago**: Medio con el que se realiza una Donación: transferencia bancaria, domiciliación bancaria, tarjeta, Bizum, efectivo o cheque.
- **Pago simulado**: Donación marcada como confirmada sin movimiento real de dinero, propia del Modo demostración.
- **Certificado de Donación**: Documento imprimible que acredita una Donación Confirmada para la deducción en el IRPF.
- **Número de certificado**: Identificador correlativo y único asignado a cada Certificado de Donación emitido.
- **Certificado Anual**: Documento que agrupa las Donaciones Confirmadas de un Donante en un Ejercicio.
- **Ejercicio**: Año natural fiscal al que pertenecen las Donaciones.
- **Ley 49/2002**: Ley 49/2002, de 23 de diciembre, de régimen fiscal de las entidades sin fines lucrativos y de los incentivos fiscales al mecenazgo.
- **Donación Periódica**: Donación que se repite con periodicidad mensual, trimestral o anual.
- **Casilla de Aceptación**: Casilla del formulario de registro, desmarcada por defecto, con la que el Visitante acepta la Política de Privacidad.
- **Aviso Legal**: Texto que identifica al titular del sitio web, según la LSSI.
- **Política de Privacidad**: Texto que informa sobre el tratamiento de datos personales, según el RGPD y la LOPDGDD.
- **Versión de la Política**: Identificador de la edición de la Política de Privacidad vigente.
- **Registro de auditoría**: Registro interno de acciones sensibles realizadas en el Sistema.
- **RGPD**: Reglamento (UE) 2016/679, Reglamento General de Protección de Datos.
- **LOPDGDD**: Ley Orgánica 3/2018, de Protección de Datos Personales y garantía de los derechos digitales.
- **LSSI**: Ley 34/2002, de servicios de la sociedad de la información y de comercio electrónico.
- **Simulador IRPF**: Función que estima la deducción en la cuota del IRPF de las Donaciones de un Donante Individual.
- **Donante recurrente**: Donante Individual con Donaciones Confirmadas en un Ejercicio y en los dos anteriores, cuyo importe anual en cada uno de los dos últimos Ejercicios es igual o superior al del Ejercicio inmediatamente anterior a él.
- **Modelo 182**: Declaración informativa anual de donativos que presenta la Entidad ante la AEAT.
- **Datos de demostración**: Conjunto de Donantes y Donaciones ficticios que se usa en la demo.
- **WCAG 2.1 AA**: Nivel AA de las Pautas de Accesibilidad para el Contenido Web 2.1.

## Requirements

### Requirement 1: Ficha de la Entidad
**User Story:** Como Administrador, quiero registrar la Ficha de la Entidad, para que sus datos fiscales aparezcan en la página pública y en los certificados.

#### Acceptance Criteria
1.1. THE Sistema SHALL almacenar una única Ficha de la Entidad con denominación, NIF, domicilio, misión, correo de contacto y la indicación de si la Entidad está acogida a la Ley 49/2002.

1.2. IF el NIF de la Ficha de la Entidad no supera la validación de NIF, THEN THE Sistema SHALL rechazar el guardado e indicar el campo con error.

1.3. IF algún campo obligatorio de la Ficha de la Entidad está vacío o el correo de contacto no tiene formato válido, THEN THE Sistema SHALL rechazar el guardado e indicar el campo con error.

1.4. THE Sistema SHALL mostrar en la página de inicio pública la denominación, la misión, el correo de contacto y la indicación de acogida a la Ley 49/2002 de la Entidad.

### Requirement 2: Registro automático de Donantes
**User Story:** Como Visitante, quiero registrarme como Donante yo mismo, para poder donar sin esperar a que el personal de la Entidad me dé de alta.

#### Acceptance Criteria
2.1. WHEN un Visitante envía el formulario de registro como Donante Individual con datos válidos, THE Sistema SHALL crear una Cuenta y un Donante con nombre, apellidos, NIF, domicilio fiscal y correo electrónico, sin intervención del Administrador.

2.2. WHEN un Visitante envía el formulario de registro como Donante Jurídico con datos válidos, THE Sistema SHALL crear una Cuenta y un Donante con razón social, NIF, domicilio fiscal y correo electrónico, sin intervención del Administrador.

2.3. IF el NIF no supera la validación de formato y de letra o dígito de control, THEN THE Sistema SHALL rechazar el registro e indicar el campo con error.

2.4. IF el NIF no corresponde al tipo de Donante seleccionado, siendo DNI o NIE para un Donante Individual y CIF para un Donante Jurídico, THEN THE Sistema SHALL rechazar el registro e indicar el campo con error.

2.5. IF el NIF o el correo electrónico ya están registrados, THEN THE Sistema SHALL rechazar el registro con un mensaje que no indique cuál de los dos datos existe.

2.6. IF la contraseña tiene menos de 12 caracteres o más de 128 caracteres, THEN THE Sistema SHALL rechazar el registro e indicar el campo con error.

2.7. WHEN el Sistema crea un Donante, THE Sistema SHALL asignarle el Estado de verificación Pendiente.

2.8. IF una misma Dirección de origen envía más de 5 formularios de registro en una hora, THEN THE Sistema SHALL rechazar los envíos siguientes e indicar cuándo puede reintentar.

2.9. THE Sistema SHALL ofrecer al Donante la modificación de su domicilio fiscal.

2.10. THE Sistema SHALL impedir que un Donante modifique su NIF, su tipo y su nombre o razón social tras su registro.

### Requirement 3: Verificación automática del Donante
**User Story:** Como Entidad, quiero que el Sistema compruebe automáticamente la identidad de cada Donante, para emitir certificados solo a personas verificadas.

#### Acceptance Criteria
3.1. WHEN el Sistema crea un Donante, THE Sistema SHALL generar un Enlace de verificación de un solo uso y entregarlo en el correo del Donante.

3.2. THE Sistema SHALL guardar de cada Enlace de verificación solo un resumen criptográfico de su token y nunca el token en claro.

3.3. THE Sistema SHALL hacer caducar cada Enlace de verificación a las 24 horas de su generación.

3.4. WHEN un Visitante abre un Enlace de verificación vigente, THE Sistema SHALL mostrar una página de confirmación sin modificar el Estado de verificación del Donante.

3.5. WHEN el Visitante confirma en la página de confirmación, THE Sistema SHALL cambiar el Estado de verificación del Donante a Verificado e invalidar el Enlace de verificación.

3.6. IF el Enlace de verificación está caducado, ya usado o no existe, THEN THE Sistema SHALL rechazarlo con un mensaje que ofrezca solicitar uno nuevo, sin indicar cuál de los tres casos se da.

3.7. WHEN un Donante con Estado de verificación Pendiente solicita un nuevo Enlace de verificación, THE Sistema SHALL invalidar los anteriores y generar uno nuevo.

3.8. IF un Donante solicita más de 3 Enlaces de verificación en una hora, THEN THE Sistema SHALL rechazar las solicitudes siguientes e indicar cuándo puede reintentar.

3.9. WHILE el Modo demostración está activo, THE Sistema SHALL mostrar en el Buzón de demostración los mensajes dirigidos a los Donantes en lugar de enviar correo real.

3.10. WHILE el Modo demostración no está activo, THE Sistema SHALL no exponer el Buzón de demostración.

3.11. WHERE la consulta a VIES está habilitada, WHEN el Sistema crea un Donante Jurídico, THE Sistema SHALL consultar VIES con su NIF y guardar el resultado como Confirmado, No consta o No disponible.

3.12. IF VIES no responde en 5 segundos o devuelve un error, THEN THE Sistema SHALL guardar el resultado No disponible y completar el registro.

3.13. THE Sistema SHALL usar el resultado de VIES solo como información adicional, sin condicionar el Estado de verificación ni rechazar el registro.

3.14. WHILE el Estado de verificación de un Donante es Pendiente, THE Sistema SHALL impedirle declarar Donaciones y obtener Certificados de Donación.

### Requirement 4: Donaciones en dinero
**User Story:** Como Donante, quiero registrar mi donación, y como Administrador, quiero confirmar las donaciones recibidas, para que solo se certifique el dinero que la Entidad ha recibido de verdad.

#### Acceptance Criteria
4.1. WHILE el Modo demostración no está activo, WHEN un Donante con Estado de verificación Verificado declara una Donación, THE Sistema SHALL guardar la fecha, el importe y la Forma de pago con el Estado de la Donación Pendiente.

4.2. IF el importe no es mayor que cero, tiene más de dos decimales o supera 1.000.000 de euros, THEN THE Sistema SHALL rechazar la Donación e indicar el campo con error.

4.3. IF la fecha de la Donación es posterior a la fecha actual, THEN THE Sistema SHALL rechazar la Donación e indicar el campo con error.

4.4. THE Sistema SHALL ofrecer como Forma de pago solo transferencia bancaria, domiciliación bancaria, tarjeta, Bizum, efectivo y cheque.

4.5. WHEN el Administrador confirma una Donación Pendiente, THE Sistema SHALL cambiar su Estado de la Donación a Confirmada y registrar quién la confirmó y cuándo.

4.6. WHEN el Administrador rechaza una Donación Pendiente, THE Sistema SHALL cambiar su Estado de la Donación a Rechazada.

4.7. IF la Donación no tiene el Estado de la Donación Pendiente, THEN THE Sistema SHALL rechazar su confirmación y su rechazo.

4.8. WHEN el Administrador registra una Donación recibida de un Donante con Estado de verificación Verificado, THE Sistema SHALL guardarla con el Estado de la Donación Confirmada.

4.9. WHILE el Modo demostración está activo, WHEN un Donante con Estado de verificación Verificado declara una Donación, THE Sistema SHALL guardarla como Confirmada y marcarla como Pago simulado.

4.10. IF una Donación tiene un Certificado de Donación emitido, THEN THE Sistema SHALL impedir modificar su Donante, su fecha, su importe, su Forma de pago y su Estado de la Donación, e impedir eliminarla.

4.11. THE Sistema SHALL mostrar los listados de Donaciones ordenados por fecha, de la más reciente a la más antigua.

### Requirement 5: Certificado de Donación imprimible
**User Story:** Como Donante, quiero descargar el certificado de mi donación, para deducirla en la declaración del IRPF.

#### Acceptance Criteria
5.1. WHEN el Administrador o el Donante titular solicita el Certificado de una Donación Confirmada de un Donante con Estado de verificación Verificado, THE Sistema SHALL mostrarlo en una página preparada para imprimir.

5.2. IF la Donación no está Confirmada o su Donante no tiene el Estado de verificación Verificado, THEN THE Sistema SHALL no emitir el Certificado de Donación e indicar el motivo.

5.3. IF la Ficha de la Entidad indica que la Entidad no está acogida a la Ley 49/2002, THEN THE Sistema SHALL no emitir el Certificado de Donación e indicar el motivo.

5.4. WHEN el Sistema genera un Certificado de Donación, THE Sistema SHALL incluir el NIF, el nombre o razón social y el domicilio fiscal del Donante, y la denominación, el NIF y el domicilio de la Entidad.

5.5. WHEN el Sistema genera un Certificado de Donación, THE Sistema SHALL incluir la mención expresa de que la Entidad está incluida entre las entidades beneficiarias del mecenazgo reguladas en la Ley 49/2002.

5.6. WHEN el Sistema genera un Certificado de Donación, THE Sistema SHALL incluir la fecha y el importe de la Donación.

5.7. WHEN el Sistema genera un Certificado de Donación, THE Sistema SHALL incluir el destino que la Entidad dará a la Donación en el cumplimiento de su finalidad específica.

5.8. WHEN el Sistema genera un Certificado de Donación, THE Sistema SHALL incluir la mención expresa del carácter irrevocable de la Donación, sin perjuicio de las normas imperativas civiles que regulan la revocación de donaciones.

5.9. WHEN el Sistema emite un Certificado de Donación por primera vez, THE Sistema SHALL asignarle un Número de certificado correlativo y único y guardar su fecha de emisión.

5.10. WHEN se solicita de nuevo el Certificado de una Donación ya emitido, THE Sistema SHALL mostrar el mismo Certificado con su Número de certificado original.

5.11. WHILE el Modo demostración está activo, THE Sistema SHALL incluir en cada Certificado de Donación la leyenda "Datos ficticios de demostración, sin validez fiscal".

### Requirement 6: Acceso, roles y seguridad
**User Story:** Como Donante y como Administrador, quiero que solo las personas autorizadas accedan a los datos personales, para proteger la información de los Donantes.

#### Acceptance Criteria
6.1. THE Sistema SHALL requerir inicio de sesión con correo electrónico y contraseña para acceder a las páginas privadas.

6.2. WHILE no hay una sesión iniciada, THE Sistema SHALL redirigir al inicio de sesión cualquier petición a una página privada.

6.3. THE Sistema SHALL guardar las contraseñas solo como resumen scrypt con coste N de 2^17, r de 8, p de 1 y una sal aleatoria distinta por Cuenta.

6.4. IF se producen 5 intentos fallidos consecutivos de inicio de sesión en una Cuenta, THEN THE Sistema SHALL bloquear esa Cuenta durante 15 minutos.

6.5. IF el correo electrónico o la contraseña son incorrectos, THEN THE Sistema SHALL mostrar el mismo mensaje de error en ambos casos.

6.6. WHEN el inicio de sesión es correcto, THE Sistema SHALL crear un nuevo identificador de sesión e invalidar el anterior.

6.7. IF un Donante solicita una Donación, un Certificado de Donación o unos datos que pertenecen a otro Donante, THEN THE Sistema SHALL responder como si el recurso no existiera.

6.8. IF un usuario con rol Donante solicita una página de administración, THEN THE Sistema SHALL denegar el acceso.

6.9. WHILE el usuario no realiza ninguna acción durante 30 minutos, THE Sistema SHALL cerrar su sesión.

6.10. THE Sistema SHALL incluir un token antifalsificación de petición entre sitios en cada formulario y validarlo en cada envío.

6.11. THE Sistema SHALL enviar las cabeceras Content-Security-Policy, X-Content-Type-Options, X-Frame-Options y Referrer-Policy en todas las respuestas.

6.12. THE Sistema SHALL enviar la cabecera Cache-Control con el valor no-store en las páginas privadas.

6.13. THE Sistema SHALL emitir la cookie de sesión con los atributos HttpOnly y SameSite y, salvo en desarrollo local por HTTP, con el atributo Secure.

6.14. THE Sistema SHALL obtener el secreto de sesión y las credenciales iniciales del Administrador de variables de entorno o generarlos de forma aleatoria, y nunca del código fuente ni de ficheros versionados.

6.15. IF una misma Dirección de origen envía más de 10 intentos de inicio de sesión en un minuto, THEN THE Sistema SHALL rechazar los intentos siguientes e indicar cuándo puede reintentar.

6.16. THE Sistema SHALL escapar todo dato introducido por usuarios al mostrarlo en páginas HTML.

6.17. WHEN se registra un Donante, se verifica un correo, se bloquea una Cuenta, se confirma o rechaza una Donación, se emite un Certificado de Donación o se exportan o suprimen datos de un Donante, THE Sistema SHALL guardar en el Registro de auditoría la acción, la fecha, el usuario y el identificador del registro afectado.

6.18. THE Sistema SHALL excluir del Registro de auditoría y de los registros de la aplicación las contraseñas, los tokens de verificación y los NIF completos.

### Requirement 7: Protección de datos
**User Story:** Como Donante, quiero saber qué datos se tratan y con qué finalidad, y poder ejercer mis derechos, para decidir si facilito mis datos.

#### Acceptance Criteria
7.1. THE Sistema SHALL mostrar un enlace al Aviso Legal y un enlace a la Política de Privacidad en todas las páginas.

7.2. WHEN el Sistema muestra un formulario que recoge datos personales, THE Sistema SHALL mostrar la información básica del tratamiento: responsable, finalidad, base jurídica, derechos reconocidos por el RGPD y un enlace a la Política de Privacidad.

7.3. WHEN el Sistema muestra el formulario de registro, THE Sistema SHALL mostrar la Casilla de Aceptación sin marcar.

7.4. IF la Casilla de Aceptación no está marcada al enviar el formulario de registro, THEN THE Sistema SHALL rechazar el registro y mostrar el motivo.

7.5. WHEN el Sistema guarda el registro de un Donante, THE Sistema SHALL guardar la fecha y hora de aceptación de la Política de Privacidad y la Versión de la Política aceptada.

7.6. THE Sistema SHALL recoger solo los datos personales necesarios para registrar Donantes, registrar Donaciones y emitir Certificados de Donación.

7.7. THE Sistema SHALL marcar el Aviso Legal y la Política de Privacidad como textos orientativos de borrador.

7.8. WHERE la consulta a VIES está habilitada, THE Sistema SHALL indicar en la información básica del formulario de registro que el NIF de los Donantes Jurídicos se consulta en VIES.

7.9. WHERE el enmascarado de datos está habilitado, THE Sistema SHALL mostrar en los listados solo los cuatro últimos caracteres del NIF de cada Donante.

7.10. WHERE el acceso a los datos propios está habilitado, WHEN un Donante solicita sus datos, THE Sistema SHALL mostrarlos y ofrecer su descarga en formato JSON.

7.11. WHERE la supresión de datos propios está habilitada, WHEN un Donante solicita su supresión y no tiene Donaciones Confirmadas, THE Sistema SHALL borrar sus datos personales.

7.12. WHERE la supresión de datos propios está habilitada, WHEN un Donante solicita su supresión y tiene Donaciones Confirmadas, THE Sistema SHALL desactivar su Cuenta y conservar solo los datos necesarios para las obligaciones fiscales de la Entidad.

### Requirement 8: Accesibilidad WCAG 2.1 AA
**User Story:** Como persona que navega solo con teclado o con lector de pantalla, quiero poder usar todas las funciones, para donar y consultar mis certificados sin barreras.

#### Acceptance Criteria
8.1. THE Sistema SHALL permitir usar todas sus funciones solo con el teclado.

8.2. THE Sistema SHALL mostrar un indicador de foco visible en cada elemento interactivo.

8.3. THE Sistema SHALL mantener un contraste mínimo de 4,5:1 entre el texto normal y su fondo.

8.4. THE Sistema SHALL asociar a cada campo de formulario una etiqueta visible y accesible para los lectores de pantalla.

8.5. THE Sistema SHALL ofrecer un texto alternativo en cada imagen informativa y un texto alternativo vacío en cada imagen decorativa.

8.6. THE Sistema SHALL usar encabezados con jerarquía correcta, sin saltar niveles, y declarar el idioma de cada página.

8.7. WHEN un formulario tiene errores de validación, THE Sistema SHALL describir cada error con texto junto al campo afectado y vincularlo a ese campo.

8.8. WHEN una página muestra el resultado de una acción, THE Sistema SHALL exponerlo en una región que los lectores de pantalla anuncien sin mover el foco.

8.9. THE Sistema SHALL permitir ampliar el texto hasta el 200 % sin pérdida de contenido ni de funcionalidad.

### Requirement 9: Diseño responsive
**User Story:** Como persona donante que usa el móvil, quiero ver la aplicación completa en pantallas pequeñas, para donar y consultar sin dificultad.

#### Acceptance Criteria
9.1. THE Sistema SHALL mostrar todas sus páginas sin desplazamiento horizontal en anchos de pantalla desde 320 píxeles.

9.2. THE Sistema SHALL mostrar los controles interactivos con un área de pulsación de al menos 44 por 44 píxeles.

9.3. WHERE la vista adaptada de listados está habilitada, WHILE el ancho de pantalla es menor de 768 píxeles, THE Sistema SHALL mostrar cada fila de los listados como un bloque apilado con sus datos etiquetados.

### Requirement 10: Ejecución local y datos de demostración
**User Story:** Como equipo de la hackathon, quiero ejecutar el Sistema en local con datos ficticios, para hacer la demo sin servicios externos.

#### Acceptance Criteria
10.1. THE Sistema SHALL guardar todos sus datos en una base de datos SQLite local.

10.2. THE Sistema SHALL funcionar en localhost sin depender de servicios externos de pago, de correo electrónico ni de almacenamiento en la nube.

10.3. THE Sistema SHALL escuchar por defecto solo en la interfaz local del equipo.

10.4. WHEN el equipo ejecuta el comando documentado de arranque, THE Sistema SHALL servir la aplicación en localhost.

10.5. WHEN el equipo ejecuta el comando de carga de datos de demostración, THE Sistema SHALL crear un Administrador, Donantes con Estado de verificación Verificado y Donaciones Confirmadas, con NIF que superan la validación de NIF y con contraseñas aleatorias que muestra una sola vez.

10.6. THE Sistema SHALL usar solo datos ficticios en los Datos de demostración, sin nombres, NIF ni domicilios reales.

### Requirement 11: Mejoras (opcionales)
**User Story:** Como Administrador, quiero certificados anuales, PDF y seguimiento de donaciones periódicas, para atender mejor a los Donantes recurrentes.

#### Acceptance Criteria
11.1. WHERE el Certificado Anual está habilitado, THE Sistema SHALL generar para cada Donante y Ejercicio un Certificado Anual que agrupe sus Donaciones Confirmadas del año natural e indique el importe total.

11.2. WHERE la exportación a PDF está habilitada, THE Sistema SHALL ofrecer los Certificados de Donación y los Certificados Anuales como archivo PDF descargable.

11.3. WHERE las Donaciones Periódicas están habilitadas, THE Sistema SHALL permitir marcar una Donación con periodicidad mensual, trimestral o anual.

11.4. WHERE el histórico por Donante está habilitado, THE Sistema SHALL mostrar en la ficha de cada Donante todas sus Donaciones y Certificados emitidos, ordenados por fecha.

11.5. WHERE el cuadro de mando de impacto está habilitado, THE Sistema SHALL mostrar al Administrador el total recaudado por mes y el número de Donantes, y al Donante el total de sus Donaciones Confirmadas.

### Requirement 12: Desafío (opcional)
**User Story:** Como Administrador, quiero estimar la deducción de cada Donante y exportar los datos para la AEAT, para cumplir con las obligaciones fiscales de la Entidad.

#### Acceptance Criteria
12.1. WHERE el Simulador IRPF está habilitado, THE Sistema SHALL estimar para un Donante Individual y un Ejercicio la deducción aplicando un porcentaje del 80 % a los primeros 250 euros donados y del 40 % al resto, con tramos y porcentajes configurables.

12.2. WHERE el Simulador IRPF está habilitado, WHEN un Donante Individual tiene Donaciones Confirmadas en un Ejercicio y en cada uno de los dos Ejercicios anteriores, y el importe anual de cada uno de los dos últimos Ejercicios es igual o superior al del Ejercicio inmediatamente anterior a él, THE Sistema SHALL marcarlo como Donante recurrente.

12.3. WHERE el Simulador IRPF está habilitado, WHEN el Donante Individual es un Donante recurrente, THE Sistema SHALL aplicar a la parte que supera los primeros 250 euros un porcentaje del 45 % en lugar del 40 %.

12.4. WHERE la exportación para el Modelo 182 está habilitada, THE Sistema SHALL generar un fichero con las Donaciones Confirmadas del Ejercicio en el formato de registro del Modelo 182 publicado por la AEAT.
