# Spec 003: Atención de tickets y alta mínima de agentes

- Estado: terminado
- Depende de: 002-creacion-listado-tickets

## 1. Objetivo
Permitir que Administradores y Agentes consulten el listado paginado de todos los tickets y sus detalles, que los Agentes cambien el estado de cualquier ticket y que el Administrador cree cuentas de Agente con datos mínimos. El Solicitante conserva el acceso exclusivo a sus propios tickets.

## 2. Alcance
### Incluye
- Alta mínima de Agente por el Administrador con nombre completo, correo y contraseña inicial definida por él.
- Listado paginado de todos los tickets y consulta de su detalle para Administradores y Agentes.
- Cambio del estado de cualquier ticket por un Agente entre los cuatro estados existentes.
- Conservación del listado y detalle propios del Solicitante según el spec 002.

### No incluye
- Tomar, asignar o reasignar tickets; comentarios o historial independiente de estados.
- Cambio obligatorio de contraseña, restablecimiento o recuperación de contraseñas.
- Edición o desactivación de cuentas, permisos finos, reportes, IA, correos, notificaciones externas o integraciones.
- Cualquier otro flujo de administración o atención no enumerado en este alcance.

## 3. Usuarios y roles
- **Administrador**: consulta todos los tickets y sus detalles; crea cuentas de Agente. No cambia estados ni asigna otros roles desde el alta.
- **Agente**: consulta todos los tickets y sus detalles y puede cambiar el estado de cualquier ticket. No existe asignación en este alcance.
- **Solicitante**: crea tickets y consulta únicamente los propios; no puede cambiar sus estados ni crear cuentas.
- **Visitante**: no puede acceder a tickets ni a la gestión de Agentes.

## 4. Requisitos funcionales
- **RF-1** El sistema debe permitir al Administrador crear una cuenta de Agente con nombre completo (máximo 200 caracteres), correo electrónico y contraseña inicial. El rol Agente se asigna exclusivamente en servidor; la cuenta queda habilitada, con correo confirmado y bajo la política predeterminada de Identity.
  - **CA-1** Dado un Administrador autenticado y datos válidos, cuando crea un Agente, entonces queda una cuenta habilitada con UrlId, correo confirmado y rol Agente, y la contraseña no vuelve a mostrarse.
  - **CA-2** Dado un actor que no es Administrador o una petición que intenta enviar un rol, cuando se solicita el alta, entonces se deniega y no se crea ni eleva una cuenta.
  - **CA-3** Dado un correo duplicado, datos inválidos o una contraseña que incumple Identity, cuando se intenta el alta, entonces no queda una cuenta parcial y se muestran errores en español.
- **RF-2** Administradores y Agentes deben consultar todos los tickets en una lista paginada y abrir cualquier detalle; Solicitantes conservan la consulta paginada y detalle limitado a sus propios tickets.
  - **CA-4** Dado un Administrador o Agente autenticado, cuando consulta el listado, entonces recibe hasta 10 tickets por página, ordenados por fecha de creación descendente y por Id interno descendente como desempate estable.
  - **CA-5** Dado un Administrador o Agente autenticado, cuando abre el detalle de un ticket existente por UrlId, entonces ve asunto, descripción, estado y fecha de creación, sin exponerse el Id interno.
  - **CA-6** Dado un Solicitante, cuando consulta listado o detalle, entonces solo obtiene sus propios tickets; un detalle ajeno e inexistente producen el mismo resultado no encontrado.
- **RF-3** Un Agente puede cambiar el estado de cualquier ticket a Abierto, En progreso, Resuelto o Cerrado. No se impone una máquina de transiciones ni se guarda un historial independiente.
  - **CA-7** Dado un Agente autenticado y un ticket existente, cuando establece cualquiera de los cuatro estados válidos, entonces se actualiza el estado vigente y la auditoría registra la modificación.
  - **CA-8** Dado un estado desconocido o un ticket inexistente, cuando se solicita el cambio, entonces se rechaza sin modificar información.
  - **CA-9** Dado un actor que no es Agente, cuando intenta cambiar el estado, entonces se deniega sin persistir cambios.
- **RF-4** El sistema debe proteger explícitamente las acciones de tickets con `Tickets.Acceder` y el alta de Agentes con `Agentes.Crear`; los roles y la propiedad se validan también en la capa de negocio, sin habilitar permisos finos.
  - **CA-10** Dado un visitante o rol no autorizado, cuando intenta una acción reservada, entonces el servidor la deniega; cada acción MVC nueva tiene `[TienePermiso]` o una excepción anónima válida y pasa la verificación compartida de endpoints.

## 5. Requisitos no funcionales
- **RNF-1** Usar únicamente tecnologías, versiones, paquetes y referencias entre proyectos autorizados por `docs/rules.md`.
- **RNF-2** Mantener la arquitectura por capas: ViewModels y controladores en Web, servicios y contratos en Negocio, persistencia exclusivamente en Datos.
- **RNF-3** Reutilizar el modelo existente de Usuario, Ticket y `EstadoTicket`; este spec no añade campos ni entidades ni requiere migración.
- **RNF-4** Las operaciones de alta y cambio de estado son POST con antifalsificación, validación del servidor y Post/Redirect/Get cuando corresponda. Las rutas públicas de tickets usan UrlId, nunca el Id interno.
- **RNF-5** Los listados son paginados, tamaño fijo 10, por fecha de creación descendente y desempate por Id interno descendente; se normalizan los números de página fuera de rango como en el spec 002.
- **RNF-6** Las consultas seleccionan solo los datos requeridos y no cargan la colección completa de tickets.
- **RNF-7** Toda operación de E/S es asíncrona y acepta `CancellationToken`; errores esperados se comunican mediante Result y mensajes en español.
- **RNF-8** Las pruebas usan xUnit v3 y NSubstitute y respetan las referencias de prueba definidas en `docs/rules.md`.
- **RNF-9** Contraseñas, tokens y datos sensibles no se registran en logs ni se almacenan en el repositorio. El alta usa la política predeterminada de Identity, sin cambio obligatorio ni restablecimiento.

## 6. Modelo de datos
Este spec no modifica el esquema de base de datos. Se reutilizan las entidades y campos ya definidos en el spec 002:

| Entidad | Campo | Regla relevante |
|---------|-------|-----------------|
| Usuario | UrlId, NombreCompleto, Email | La cuenta de Agente reutiliza el identificador público y límites existentes; el correo queda confirmado al crearla. |
| Rol | Nombre | El alta asigna `Agente` exclusivamente en servidor. |
| Ticket | UrlId, Asunto, Descripcion, Estado, SolicitanteId | Se conserva el modelo actual; el Id interno no se expone. |
| EstadoTicket | valores | `Abierto`, `EnProgreso`, `Resuelto`, `Cerrado`; la interfaz existente muestra “En progreso”. |

No se añade `AgenteAsignadoId`, una entidad de comentarios ni campos de historial.

## 7. Interfaces
- `AgentesController.Create` GET/POST → alta mínima de Agente mediante `IAccountService`; ambas acciones requieren `Agentes.Crear` y rol Administrador. POST valida antifalsificación.
- `TicketsController.Index` GET → listado paginado global para Administrador y Agente; listado propio para Solicitante.
- `TicketsController.Details` GET → detalle global para Administrador y Agente; detalle limitado al propietario para Solicitante.
- `TicketsController.ChangeStatus` POST → recibe UrlId y estado enum; solo un Agente puede cambiarlo.
- `ITicketService` / `ITicketRepository` → consultas paginadas globales y por propietario, detalle global y por propietario, y cambio de estado; las reglas de rol y propiedad se aplican en Negocio.
- `IAccountService` → alta segura de usuario con rol Agente fijo; los detalles de Identity no salen hacia controladores.
- Permisos generales: `Tickets.Acceder` para consulta/cambio de estado y `Agentes.Crear` para alta. La semilla mantiene su concesión común de catálogo, y los roles requeridos se validan en los endpoints y en Negocio. No se crean permisos finos.

## 8. Criterios de aceptación
Los criterios CA-1 a CA-10 de la sección 4 se convierten en pruebas unitarias/de controlador de acuerdo con las referencias autorizadas; las consultas de persistencia se verifican conforme a la matriz de `docs/rules.md`.

## 9. Casos límite y errores
- Correo duplicado o contraseña que incumple Identity: mostrar errores en español sin dejar una cuenta parcial.
- Actor distinto de Administrador que intenta crear Agentes, incluso con una petición manipulada: denegar la operación.
- Ticket inexistente o eliminado lógicamente: responder no encontrado sin revelar datos.
- Solicitante que intenta consultar un ticket ajeno: responder igual que para un ticket inexistente.
- Estado fuera del enum: rechazar sin persistir cambios.
- Administrador o Solicitante que intenta cambiar estado: denegar sin modificar el ticket.
- Número de página menor que uno o superior al total: normalizar según el comportamiento del spec 002.
- Cancelación solicitada: propagar `CancellationToken` y no representar la operación como exitosa.
- Fallo inesperado: procesarlo mediante el manejador global sin exponer detalles técnicos ni datos sensibles.

## 10. Preguntas abiertas
- Ninguna para planificar. Decisiones aplicadas: todo Agente puede cambiar el estado de cualquier ticket porque no existe asignación en este alcance; se reutilizan la página de 10 y el orden del spec 002; se mantiene el nombre visual “En progreso” del enum `EnProgreso`; no se requiere migración.
