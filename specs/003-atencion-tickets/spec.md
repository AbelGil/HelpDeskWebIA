# Spec 003: Atención de tickets y alta mínima de agentes

- Estado: borrador
- Depende de: 002-creacion-listado-tickets

## 1. Objetivo
Permitir que el administrador cree cuentas de agente con el mínimo de datos y que los agentes atiendan tickets existentes: consulten la cola, tomen tickets sin asignar, cambien su estado y agreguen comentarios. Los comentarios de atención quedan visibles para el solicitante propietario y los agentes autorizados, sin incluir administración general de cuentas o permisos.

## 2. Alcance
### Incluye
- Alta de agente por el administrador con nombre completo, correo y contraseña inicial definida por él.
- Asignación del rol Agente en el servidor; la cuenta queda habilitada al crearse.
- Listado paginado de tickets para agentes, con consulta de los detalles y comentarios compartidos.
- Toma atómica de un ticket sin asignación por parte de un agente autenticado.
- Cambio del estado de un ticket por su agente asignado, escogiendo entre los cuatro estados acordados.
- Comentarios escritos por el agente asignado y consulta de esos comentarios por el solicitante dueño y los agentes autorizados.

### No incluye
- Cambio obligatorio de contraseña en primer ingreso, restablecimiento de contraseñas o recuperación autónoma.
- Administración de cuentas de usuario más allá de crear agentes, desactivar cuentas o modificar perfiles.
- Permisos finos o una interfaz para administrar permisos; reportes, IA, correos, notificaciones externas o integraciones.
- Comentarios privados, adjuntos, edición/eliminación de comentarios, historial independiente de estados o reapertura con reglas de transición.
- Asignación administrativa o reasignación de tickets ya tomados.

## 3. Usuarios y roles
- **Administrador**: crea una cuenta de agente indicando nombre completo, correo y contraseña inicial. No puede asignar otros roles ni modificar permisos desde este flujo.
- **Agente**: consulta la cola paginada y los tickets, toma los que no tienen agente, actualiza el estado de los que tiene asignados y agrega comentarios a esos tickets.
- **Solicitante**: consulta sus tickets y todos los comentarios compartidos de sus tickets; no puede tomar tickets, cambiar estados ni escribir comentarios.
- **Visitante**: no puede acceder a la gestión de agentes ni a la atención de tickets.

## 4. Requisitos funcionales
- **RF-1** El sistema debe permitir al Administrador crear una cuenta de Agente con nombre completo (máximo 200 caracteres), correo electrónico y contraseña inicial, asignando el rol Agente exclusivamente en servidor. La cuenta queda habilitada sin confirmación por correo y usa la política predeterminada de Identity.
  - **CA-1** Dado un administrador autenticado y datos válidos, cuando crea un agente, entonces queda una cuenta habilitada con UrlId, correo único confirmado y rol Agente, y la aplicación confirma el alta sin mostrar la contraseña posteriormente.
  - **CA-2** Dado un usuario que no tiene permiso de administrador, cuando intenta crear un agente o enviar otro rol en la petición, entonces el servidor deniega la operación y no crea ni eleva ninguna cuenta.
  - **CA-3** Dado un correo duplicado, modelo inválido o contraseña que no cumple la política predeterminada de Identity, cuando se intenta crear el agente, entonces no se crea una cuenta parcial y se muestran errores en español.
- **RF-2** El sistema debe permitir a los agentes consultar los tickets existentes en una lista paginada y abrir sus detalles. El solicitante continúa viendo solo los suyos.
  - **CA-4** Dado un agente autenticado, cuando consulta la cola, entonces ve como máximo 10 tickets por página, ordenados del más reciente al más antiguo, con estado y datos necesarios para decidir si toma uno.
  - **CA-5** Dado un solicitante, cuando consulta su listado o detalle, entonces solo ve sus tickets y los comentarios compartidos; un usuario ajeno recibe respuesta no encontrada para detalles de tickets que no le pertenecen.
- **RF-3** Un agente debe poder tomar un ticket únicamente cuando no tiene agente asignado. La asignación se realiza al agente autenticado y debe ser atómica ante solicitudes concurrentes.
  - **CA-6** Dado un ticket sin asignación, cuando un agente lo toma, entonces queda asignado a ese agente y la operación confirma el resultado.
  - **CA-7** Dados dos agentes que intentan tomar simultáneamente el mismo ticket, cuando se procesan ambas solicitudes, entonces solo una asignación tiene éxito y la otra recibe un conflicto sin sobrescribir al ganador.
  - **CA-8** Dado un ticket asignado, cuando otro agente intenta tomarlo, entonces se rechaza la operación y se conserva la asignación existente.
- **RF-4** El agente asignado debe poder cambiar el estado de su ticket a cualquiera de los valores permitidos: Abierto, En progreso, Resuelto o Cerrado. No se define una máquina de transiciones ni se guarda un historial separado.
  - **CA-9** Dado un ticket asignado al agente autenticado y un estado permitido, cuando el agente actualiza el estado, entonces el estado vigente cambia y queda actualizado `FechaModificacion` según la auditoría.
  - **CA-10** Dado un estado desconocido o un ticket asignado a otro agente, cuando se solicita un cambio, entonces se rechaza sin modificar el ticket.
- **RF-5** El agente asignado debe poder agregar comentarios compartidos al ticket. Los comentarios no son privados y no se editan ni eliminan desde la aplicación.
  - **CA-11** Dado un agente asignado y un texto válido, cuando publica un comentario, entonces se guarda con su autor, ticket, fecha UTC y contenido, y aparece en el detalle del ticket.
  - **CA-12** Dado un solicitante propietario, cuando consulta el detalle, entonces puede leer todos los comentarios compartidos; no puede crear comentarios ni leer comentarios de tickets ajenos.
  - **CA-13** Dado un agente que no tiene asignado el ticket, cuando intenta publicar un comentario, entonces se deniega sin persistirlo.
- **RF-6** El sistema debe proteger de forma explícita las acciones de tickets con el permiso compartido `Tickets.Acceder` y el alta de agentes con `Agentes.Crear`; la capa de negocio aplica las restricciones según rol, propiedad y asignación, sin habilitar administración de permisos finos.
  - **CA-14** Dado un visitante, solicitante u otro agente, cuando intenta ejecutar una operación reservada al administrador o al agente asignado, entonces se deniega y no se modifica información.
  - **CA-15** Dada una nueva acción MVC incorporada en estos flujos, cuando se ejecuta la verificación compartida de endpoints, entonces posee `[TienePermiso]` o una excepción anónima ya permitida y la aplicación/test no informa acciones inválidas.

## 5. Requisitos no funcionales
- **RNF-1** Usar únicamente tecnologías, versiones, paquetes y referencias entre proyectos autorizados por `docs/rules.md`.
- **RNF-2** Mantener la arquitectura por capas, ViewModels en Web, servicios y contratos en Negocio y persistencia exclusivamente en Datos.
- **RNF-3** Las nuevas entidades de negocio usan UrlId ULID y `EntidadAuditable`, fechas UTC, borrado lógico y filtro global. Las claves internas no se exponen.
- **RNF-4** Las operaciones de alta, asignación, cambio de estado y comentario son POST con antifalsificación, validación del servidor y Post/Redirect/Get cuando corresponda.
- **RNF-5** El acto de tomar un ticket debe evitar que dos agentes se asignen el mismo ticket, usando una operación de persistencia que compruebe la condición de no asignado de forma atómica.
- **RNF-6** La cola y los comentarios se consultan en forma paginada o acotada según corresponda; las consultas seleccionan solo datos necesarios.
- **RNF-7** Toda operación de E/S es asíncrona y acepta `CancellationToken`; errores esperados se comunican mediante Result y mensajes en español.
- **RNF-8** Las pruebas usan xUnit v3 y NSubstitute y respetan las referencias de prueba definidas en `docs/rules.md`.
- **RNF-9** Contraseñas, tokens y datos sensibles no se registran en logs ni se almacenan en el repositorio. La cuenta de agente usa la política de contraseña predeterminada de Identity, sin flujo de cambio obligatorio ni restablecimiento en el alcance.

## 6. Modelo de datos
| Entidad | Campo | Tipo | Reglas |
|---------|-------|------|--------|
| Usuario | UrlId | Ulid / `CHAR(26)` | El identificador público del agente sigue el modelo del spec 001. |
| Usuario | NombreCompleto | texto | Obligatorio también para las cuentas creadas como Agente; longitud máxima 200 caracteres. |
| Usuario | Email | Identity | Obligatorio y único; longitud máxima de Identity (256 caracteres); queda confirmado al crear al agente porque no hay flujo de confirmación por correo. |
| Rol | nombre | Identity | Se asigna `Agente` en el servidor; no se acepta desde el formulario. |
| Ticket | AgenteAsignadoId | int nullable | FK a Usuario; nulo hasta que un agente lo toma. Id interno nunca se expone. |
| Ticket | Estado | EstadoTicket | Abierto, EnProgreso, Resuelto o Cerrado; se conserva un solo estado vigente. |
| ComentarioTicket | Id | int IDENTITY | Clave interna no expuesta. |
| ComentarioTicket | UrlId | Ulid / `CHAR(26)` | Obligatorio, único, creado por Negocio según `docs/rules.md`; el Id interno no se expone. |
| ComentarioTicket | TicketId | int | FK a Ticket; solo se accede mediante el ticket autorizado. |
| ComentarioTicket | AutorId | int | FK a Usuario agente que escribió el comentario. |
| ComentarioTicket | Contenido | texto | Obligatorio; máximo 2000 caracteres; compartido, sin indicador privado. |
| ComentarioTicket | auditoría y borrado lógico | según reglas | Hereda `EntidadAuditable`; la fecha de creación es UTC. |

## 7. Interfaces
- `AgentesController.Create` GET/POST → alta mínima de agente, protegida con permiso general reservado al Administrador; POST valida antifalsificación. No existen Edit, Delete, ResetPassword o ChangePassword.
- `TicketsController.Index` GET → cola paginada para agente; al solicitante autenticado sigue mostrando solo sus propios tickets.
- `TicketsController.Details` GET → datos y comentarios compartidos para agentes autorizados y solicitante propietario.
- `TicketsController.Take` POST → intenta asignar el ticket sin asignación al agente autenticado; devuelve conflicto si otro agente ya lo tomó.
- `TicketsController.ChangeStatus` POST → recibe UrlId y estado enum validado; solo el agente asignado puede modificar.
- `TicketsController.AddComment` POST → agrega comentario compartido de hasta 2000 caracteres; solo el agente asignado puede escribir.
- `ITicketService` / repositorios → operaciones de cola, toma condicional, cambio de estado, consulta de comentarios y alta de comentario, manteniendo las reglas fuera del controlador.
- `IAccountService` o contrato de aplicación equivalente → creación segura de usuario con rol Agente; los detalles de Identity no salen hacia controladores.
- Permisos generales: `Tickets.Acceder` para Solicitante y Agente, y `Agentes.Crear` para Administrador. No se crean permisos por operación, estado, comentario ni campo; las restricciones de rol, propiedad y agente asignado se validan en negocio.

## 8. Criterios de aceptación
Los criterios CA-1 a CA-15 de la sección 4 se convierten en pruebas unitarias/de controlador y, cuando corresponda, validaciones de persistencia de acuerdo con las referencias autorizadas.

## 9. Casos límite y errores
- Correo ya utilizado: mostrar un error de duplicado sin crear otra cuenta ni revelar información innecesaria.
- Contraseña inicial que incumple Identity: no crear cuenta parcial; mostrar los errores de validación en español.
- Ticket ya asignado al intentar tomarlo: conservar el agente asignado y mostrar un conflicto accionable.
- Ticket inexistente, eliminado o fuera del acceso del solicitante: responder no encontrado sin revelar datos.
- Cambio de estado inválido o comentario vacío/excesivamente largo: rechazar sin persistir cambios.
- Agente no asignado al ticket que intenta cambiar estado o comentar: denegar sin modificarlo.
- Cancelación solicitada: propagar `CancellationToken` y no representar la operación como exitosa.
- Fallo inesperado: procesarlo mediante el manejador global sin exponer detalles técnicos ni datos sensibles.

## 10. Preguntas abiertas
- Ninguna para planificar este spec. Decisiones recomendadas: los comentarios son compartidos con el solicitante; solo el agente asignado puede escribirlos; cualquier transición entre los cuatro estados es válida; no se conserva historial de estados.
